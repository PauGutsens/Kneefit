using System.Collections;
using KneeFit.Core;
using UnityEngine;
using UnityEngine.Events;

namespace KneeFit.Baseball
{
    public class BaseballGame : MonoBehaviour
    {
        [SerializeField] PlayerHeights _heights;
        [SerializeField] Transform _head;
        [SerializeField] Transform _batter;
        [SerializeField] BaseballBall _ballPrefab;
        [SerializeField] Transform _marker;
        [SerializeField] PalmCatcher[] _catchers;

        [Header("Session (from the physio's configuration)")]
        [SerializeField] PitchProfile _profile;
        [SerializeField, Min(1)] int _ballsPerSet = 5;
        [SerializeField, Min(1)] int _sets = 3;
        [SerializeField, Range(0.1f, 1f)] float _targetProgress = 0.6f;
        [SerializeField, Range(0f, 0.5f)] float _lowThreshold = 0.3f;
        [SerializeField, Range(0f, 0.4f)] float _hysteresis = 0.2f;
        [SerializeField] float _pauseBetween = 1.5f;

        public UnityEvent<int, int> OnFinished;
        public UnityEvent OnCaught;
        public UnityEvent OnMissed;
        public UnityEvent OnRejected;

        BaseballBall _current;
        bool _caughtCurrent;

        public RiseGate Gate { get; private set; }
        public bool Calibrated { get; private set; }
        public PitchProfile Profile => _profile;
        public bool BallInFlight => _current != null && _current.Current == BaseballBall.State.Flying;
        public int Caught { get; private set; }
        public int Thrown { get; private set; }

        void Awake() => Gate = new RiseGate(_targetProgress, _lowThreshold, _hysteresis);

        IEnumerator Start()
        {
            foreach (PalmCatcher c in _catchers)
            {
                c.OnTiptoe = () => Gate.Ready;
                c.Radius = _profile.catchRadius;
                c.OnRejected.AddListener(OnRejected.Invoke);
            }
            if (_marker != null) _marker.gameObject.SetActive(false);

            yield return _heights.Calibrate(PlayerHeights.Level.Standing, PlayerHeights.Level.Tiptoe);
            Gate.SetRange(_heights.Get(PlayerHeights.Level.Standing), _heights.Get(PlayerHeights.Level.Tiptoe));
            Calibrated = true;

            for (int set = 0; set < _sets; set++)
            {
                for (int i = 0; i < _ballsPerSet; i++)
                {
                    yield return new WaitUntil(() => CanPitch(_profile.throwWhenOnTiptoe, Gate.Armed, Gate.Low, Gate.Ready));
                    Pitch();
                    yield return new WaitUntil(() => _current == null);

                    if (_caughtCurrent)
                    {
                        Caught++;
                        Gate.Consume();
                        OnCaught?.Invoke();
                    }
                    else OnMissed?.Invoke();

                    if (_marker != null) _marker.gameObject.SetActive(false);
                    yield return new WaitForSeconds(_pauseBetween);
                }
            }
            OnFinished?.Invoke(Caught, Thrown);
        }

        void Update()
        {
            if (Calibrated) Gate.Tick(_heights.HeadHeight);
        }

        void Pitch()
        {
            Vector3 headFlat = new Vector3(_head.position.x, 0f, _head.position.z);
            Vector3 forward = _batter.position - _head.position;
            forward.y = 0f;
            float lateral = Random.Range(-_profile.lateralSpread, _profile.lateralSpread);
            Vector3 target = PitchMath.Target(headFlat, forward, RigFloor() + _heights.Get(PlayerHeights.Level.Tiptoe), _profile.heightAboveTiptoe, lateral);

            _caughtCurrent = false;
            _current = Instantiate(_ballPrefab, _batter.position, Quaternion.identity);
            foreach (Collider batter in _batter.GetComponentsInChildren<Collider>())
                foreach (Collider ball in _current.GetComponentsInChildren<Collider>())
                    Physics.IgnoreCollision(batter, ball);
            _current.OnDone += b =>
            {
                _caughtCurrent = b.Current == BaseballBall.State.Caught;
                _current = null;
            };
            float gravity = PitchMath.ArcGravity(_profile.arcHeight, _profile.flightTime);
            _current.Launch(PitchMath.LaunchVelocity(_batter.position, target, _profile.flightTime, gravity), gravity);
            Thrown++;

            if (_marker != null)
            {
                _marker.position = new Vector3(target.x, RigFloor() + 0.005f, target.z);
                _marker.gameObject.SetActive(true);
            }
        }

        float RigFloor() => _head.position.y - _heights.HeadHeight;

        public static bool CanPitch(bool throwWhenOnTiptoe, bool armed, bool low, bool ready) =>
            throwWhenOnTiptoe ? ready : armed && low;
    }
}
