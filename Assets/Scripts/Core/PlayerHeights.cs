using System.Collections;
using Oculus.Interaction;
using Oculus.Interaction.Input;
using UnityEngine;

namespace KneeFit.Core
{
    public class PlayerHeights : MonoBehaviour
    {
        public enum Level { Seated, Standing, Tiptoe }

        [SerializeField] Transform _head;
        [SerializeField] Transform _rig;

        [Header("Start each measurement by joining the palms")]
        [SerializeField, Interface(typeof(IHand))] Object _leftHand;
        [SerializeField, Interface(typeof(IHand))] Object _rightHand;
        [SerializeField] float _palmsTogether = 0.08f;
        [SerializeField] float _palmsApart = 0.15f;
        [SerializeField] float _clapMaxBelowEyes = 0.45f;

        [Header("Calibration")]
        [SerializeField] float _seatedWait = 5f;
        [SerializeField] float _minRise = 0.15f;
        [SerializeField] float _stillTime = 1f;
        [SerializeField] float _stepTimeout = 20f;
        [SerializeField] float _fallbackStandingDelta = 0.4f;
        [SerializeField] float _minTiptoeRise = 0.03f;
        [SerializeField] float _fallbackTiptoeDelta = 0.05f;

        [Header("Texts")]
        [SerializeField] string _sitText = "Siéntate bien y junta las palmas delante del pecho";
        [SerializeField] string _standText = "Ponte de pie del todo y junta las palmas delante del pecho";
        [SerializeField] string _tiptoeText = "Ponte de puntillas y aguanta un momento";

        readonly float[] _heights = new float[3];
        readonly bool[] _has = new bool[3];

        public float HeadHeight => _head.position.y - _rig.position.y;
        public string Instruction { get; private set; } = "";
        public bool Calibrating { get; private set; }

        public bool Has(Level level) => _has[(int)level];
        public float Get(Level level) => _heights[(int)level];

        public void Set(Level level, float height)
        {
            _heights[(int)level] = height;
            _has[(int)level] = true;
        }

        public IEnumerator Calibrate(params Level[] levels)
        {
            Calibrating = true;
            foreach (Level level in levels)
            {
                if (Has(level)) continue;
                if (level == Level.Seated) yield return MeasureSeated();
                else if (level == Level.Standing) yield return MeasureStanding();
                else yield return MeasureTiptoe();
            }
            Instruction = "";
            Calibrating = false;
        }

        IEnumerator MeasureSeated()
        {
            Instruction = _sitText;
            float wait = HasHands ? 1f : _seatedWait;
            if (HasHands) yield return WaitClap();
            float sum = 0f;
            int samples = 0;
            for (float t = 0f; t < wait; t += Time.deltaTime)
            {
                if (t >= wait - 1f) { sum += HeadHeight; samples++; }
                yield return null;
            }
            Set(Level.Seated, sum / Mathf.Max(samples, 1));
        }

        IEnumerator MeasureStanding()
        {
            Instruction = _standText;
            if (HasHands) yield return WaitClap();
            float seated = Has(Level.Seated) ? Get(Level.Seated) : HeadHeight;
            float minHeight = Has(Level.Seated) ? seated + _minRise : HeadHeight - 0.02f;
            float measured = 0f;
            bool found = false;
            yield return WaitStill(minHeight, h => { measured = h; found = true; });
            Set(Level.Standing, ResolveStanding(seated, measured, found, Has(Level.Seated) ? _fallbackStandingDelta : 0f));
        }

        IEnumerator MeasureTiptoe()
        {
            Instruction = _tiptoeText;
            float standing = Get(Level.Standing);
            float measured = 0f;
            bool found = false;
            yield return WaitStill(standing + 0.02f, h => { measured = h; found = true; });
            Set(Level.Tiptoe, ResolveTiptoe(standing, measured, found, _minTiptoeRise, _fallbackTiptoeDelta));
        }

        bool HasHands => _leftHand is IHand && _rightHand is IHand;

        IEnumerator WaitClap()
        {
            var clap = new ClapGate(_palmsTogether, _palmsApart);
            while (!clap.Tick(PalmDistance())) yield return null;
        }

        float PalmDistance()
        {
            var left = (IHand)_leftHand;
            var right = (IHand)_rightHand;
            if (!left.IsTrackedDataValid || !right.IsTrackedDataValid) return float.MaxValue;
            if (!left.GetJointPose(HandJointId.HandPalm, out Pose l) || !right.GetJointPose(HandJointId.HandPalm, out Pose r)) return float.MaxValue;
            if ((l.position.y + r.position.y) / 2f < _head.position.y - _clapMaxBelowEyes) return float.MaxValue;
            return Vector3.Distance(l.position, r.position);
        }

        IEnumerator WaitStill(float minHeight, System.Action<float> onFound)
        {
            float anchor = 0f, anchorTime = -1f, start = Time.time;
            while (Time.time - start < _stepTimeout)
            {
                if (StoodStill(HeadHeight, Time.time, minHeight, 0.02f, _stillTime, ref anchor, ref anchorTime))
                {
                    onFound(anchor);
                    yield break;
                }
                yield return null;
            }
        }

        public static bool StoodStill(float height, float time, float minHeight, float tolerance, float stillTime,
                                      ref float anchor, ref float anchorTime)
        {
            if (height < minHeight) { anchorTime = -1f; return false; }
            if (anchorTime < 0f || Mathf.Abs(height - anchor) > tolerance) { anchor = height; anchorTime = time; return false; }
            return time - anchorTime >= stillTime;
        }

        public static float ResolveStanding(float seated, float measured, bool found, float fallback) =>
            found ? measured : seated + fallback;

        public static float ResolveTiptoe(float standing, float measured, bool found, float minRise, float fallback) =>
            found && measured - standing >= minRise ? measured : standing + fallback;
    }
}
