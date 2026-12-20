using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace KneeFit.Basketball
{
    public class BasketballGame : MonoBehaviour
    {
        [SerializeField] PlayerTeleport _teleport;
        [SerializeField] BallRack[] _racks;
        [SerializeField] Transform _hoopTarget;
        [SerializeField] StandUpDetector _standUp;
        [SerializeField] bool _grabOnlyWhenSeated = true;

        [Header("Session (from the physio's configuration)")]
        [SerializeField, Min(1)] int _ballsPerRack = 5;
        [SerializeField, Min(1)] int _racksToPlay = 5;
        [SerializeField] ShotProfile _profile;

        [Header("Throw detection")]
        [SerializeField] float _minThrowSpeed = 0.4f;

        public UnityEvent<int, int> OnFinished;
        public UnityEvent OnNeedStandUp;

        public int Score { get; private set; }
        public int Shots { get; private set; }
        public int CurrentRack { get; private set; }
        public bool Holding { get; internal set; }
        public bool CanGrabFromRack => !_grabOnlyWhenSeated || (_standUp != null && _standUp.Seated);

        IEnumerator Start()
        {
            int racks = Mathf.Min(_racksToPlay, _racks.Length);
            for (int i = 0; i < racks; i++) _racks[i].Fill(_ballsPerRack, this);

            for (CurrentRack = 0; CurrentRack < racks; CurrentRack++)
            {
                BallRack rack = _racks[CurrentRack];
                yield return _teleport.MoveTo(rack.PlayerSpot);
                if (!_standUp.Calibrated) yield return _standUp.RunCalibration();
                yield return new WaitUntil(() => rack.Done);
            }
            OnFinished?.Invoke(Score, Shots);
        }

        public bool TryGetShotVelocity(Vector3 from, Vector3 handVelocity, out Vector3 velocity)
        {
            velocity = handVelocity;
            Vector3 target = _hoopTarget.position;
            if (ShotAssist.ForwardSpeed(handVelocity, from, target) < _minThrowSpeed) return false;
            if (!_standUp.ReadyToThrow)
            {
                OnNeedStandUp?.Invoke();
                return false;
            }
            _standUp.ConsumeThrow();
            velocity = ShotAssist.Assisted(handVelocity, from, target, -Physics.gravity.y, _profile);
            return true;
        }

        public void RegisterShot() => Shots++;
        public void RegisterScore() => Score++;
    }
}
