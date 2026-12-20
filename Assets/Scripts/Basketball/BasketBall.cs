using Oculus.Interaction;
using UnityEngine;

namespace KneeFit.Basketball
{
    [RequireComponent(typeof(Rigidbody))]
    public class BasketBall : MonoBehaviour
    {
        [SerializeField] Grabbable _grabbable;
        [SerializeField] float _flightLifetime = 4f;
        [SerializeField] float _afterScoreLifetime = 1f;

        enum State { InRack, Held, Flying }

        Rigidbody _rb;
        BallRack _rack;
        BasketballGame _game;
        State _state = State.InRack;
        bool _pendingRelease;
        Vector3 _handVelocity;
        float _endTime;
        bool _scored;
        IInteractable[] _grabInteractables;
        bool _grabEnabled = true;

        public void Init(BallRack rack, BasketballGame game)
        {
            _rack = rack;
            _game = game;
        }

        void Awake()
        {
            _rb = GetComponent<Rigidbody>();
            if (_grabbable == null) _grabbable = GetComponentInChildren<Grabbable>();
            _grabbable.InjectOptionalRigidbody(_rb);
            _rb.isKinematic = true;
            _grabInteractables = GetComponentsInChildren<IInteractable>(true);
        }

        void Start()
        {
            _grabbable.WhenPointerEventRaised += OnPointerEvent;
            _grabbable.VelocityThrow.WhenThrown += OnThrown;
        }

        void OnDestroy()
        {
            if (_grabbable == null) return;
            _grabbable.WhenPointerEventRaised -= OnPointerEvent;
            if (_grabbable.VelocityThrow != null) _grabbable.VelocityThrow.WhenThrown -= OnThrown;
        }

        void OnPointerEvent(PointerEvent evt)
        {
            if (evt.Type == PointerEventType.Select && _state == State.InRack)
            {
                _state = State.Held;
                _game.Holding = true;
                _rack.Take(this);
            }
            else if (evt.Type == PointerEventType.Unselect && _state == State.Held && _grabbable.SelectingPointsCount == 0)
            {
                _handVelocity = Vector3.zero;
                _pendingRelease = true;
            }
        }

        void OnThrown(Vector3 velocity, Vector3 torque) => _handVelocity = velocity;

        void FixedUpdate()
        {
            if (!_pendingRelease) return;
            _pendingRelease = false;
            _game.Holding = false;

            if (_game.TryGetShotVelocity(transform.position, _handVelocity, out Vector3 velocity))
            {
                _state = State.Flying;
                _endTime = Time.time + _flightLifetime;
                _rb.isKinematic = false;
                _rb.useGravity = true;
                _rb.linearVelocity = velocity;
                _game.RegisterShot();
            }
            else
            {
                _state = State.InRack;
                _rb.isKinematic = true;
                _rack.Return(this);
            }
        }

        void Update()
        {
            if (_state == State.InRack && _game != null) SetGrabbable(_game.CanGrabFromRack);

            if (_state == State.Flying && Time.time >= _endTime)
            {
                _rack.Finished(this);
                Destroy(gameObject);
            }
        }

        void SetGrabbable(bool on)
        {
            if (on == _grabEnabled) return;
            _grabEnabled = on;
            foreach (IInteractable i in _grabInteractables)
            {
                if (on) i.Enable();
                else i.Disable();
            }
        }

        public void TryScore()
        {
            if (_state != State.Flying || _scored) return;
            _scored = true;
            _endTime = Mathf.Min(_endTime, Time.time + _afterScoreLifetime);
            _game.RegisterScore();
        }
    }
}
