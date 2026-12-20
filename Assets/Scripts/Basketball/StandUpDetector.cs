using System.Collections;
using KneeFit.Core;
using UnityEngine;
using UnityEngine.Events;

namespace KneeFit.Basketball
{
    public class StandUpDetector : MonoBehaviour
    {
        [SerializeField] PlayerHeights _heights;

        [Header("Session (from the physio's configuration)")]
        [SerializeField, Range(0.1f, 1f)] float _targetProgress = 0.5f;

        [SerializeField, Range(0f, 0.5f)] float _seatedThreshold = 0.15f;
        [SerializeField, Range(0f, 0.3f)] float _seatedHysteresis = 0.1f;
        [SerializeField] string _sitToStartText = "Siéntate para empezar";

        public UnityEvent OnReady;
        public UnityEvent OnSitDown;

        RiseGate _gate;
        string _instruction = "";

        RiseGate Gate
        {
            get
            {
                if (_gate != null) return _gate;
                _gate = new RiseGate(_targetProgress, _seatedThreshold, _seatedHysteresis);
                _gate.OnReady += () => OnReady?.Invoke();
                _gate.OnBackLow += () => OnSitDown?.Invoke();
                return _gate;
            }
        }

        public bool Calibrated { get; private set; }
        public string CalibrationInstruction => _heights != null && _heights.Calibrating ? _heights.Instruction : _instruction;
        public float Progress => Gate.Progress;
        public bool Armed => Gate.Armed;
        public float TargetProgress => _targetProgress;
        public bool ReadyToThrow => Gate.Ready;
        public bool Seated => Calibrated && Gate.Low;

        public void Calibrate(float seatedHeight, float standingHeight)
        {
            Gate.SetRange(seatedHeight, Mathf.Max(standingHeight, seatedHeight + 0.05f));
            Calibrated = true;
        }

        public void ConsumeThrow() => Gate.Consume();

        void Update()
        {
            if (Calibrated) Tick(_heights.HeadHeight);
        }

        public IEnumerator RunCalibration()
        {
            Calibrated = false;
            yield return _heights.Calibrate(PlayerHeights.Level.Seated, PlayerHeights.Level.Standing);
            Calibrate(_heights.Get(PlayerHeights.Level.Seated), _heights.Get(PlayerHeights.Level.Standing));

            _instruction = _sitToStartText;
            yield return new WaitUntil(() => Seated);
            _instruction = "";
        }

        public void Tick(float headHeight) => Gate.Tick(headHeight);
    }
}
