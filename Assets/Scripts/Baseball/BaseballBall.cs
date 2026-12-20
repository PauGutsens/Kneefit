using System;
using UnityEngine;

namespace KneeFit.Baseball
{
    [RequireComponent(typeof(Rigidbody))]
    public class BaseballBall : MonoBehaviour
    {
        public enum State { Flying, Caught, Missed }

        [SerializeField] float _lifetime = 4f;
        [SerializeField] float _afterCatchTime = 1f;
        [SerializeField, Range(0f, 1f)] float _bounce = 0.4f;

        const float PalmSurface = 0.02f;

        Rigidbody _rb;
        float _gravity;
        bool _customGravity;
        float _endTime;
        bool _done;

        public State Current { get; private set; } = State.Flying;
        public bool Rejected { get; private set; }
        public event Action<BaseballBall> OnDone;

        void Awake() => _rb = GetComponent<Rigidbody>();

        public void Launch(Vector3 velocity, float gravity)
        {
            _rb.isKinematic = false;
            _rb.useGravity = false;
            _gravity = gravity;
            _customGravity = true;
            _rb.linearVelocity = velocity;
            _endTime = Time.time + _lifetime;
        }

        public void Catch(Transform palm, Vector3 palmNormal)
        {
            if (Current != State.Flying) return;
            Current = State.Caught;
            _rb.isKinematic = true;
            float radius = GetComponent<Collider>().bounds.extents.x;
            transform.position = palm.position + palmNormal.normalized * (radius + PalmSurface);
            transform.SetParent(palm, true);
            _endTime = Time.time + _afterCatchTime;
        }

        public void Reject(Vector3 palmPosition)
        {
            if (Current != State.Flying || Rejected) return;
            Rejected = true;
            FallNormally();
            Vector3 normal = (transform.position - palmPosition).normalized;
            _rb.linearVelocity = Vector3.Reflect(_rb.linearVelocity, normal) * _bounce;
        }

        void OnCollisionEnter(Collision collision)
        {
            if (Current != State.Flying) return;
            Current = State.Missed;
            FallNormally();
            _endTime = Mathf.Min(_endTime, Time.time + 0.5f);
        }

        void FallNormally()
        {
            _customGravity = false;
            _rb.useGravity = true;
        }

        void FixedUpdate()
        {
            if (_customGravity && !_rb.isKinematic) _rb.AddForce(Vector3.down * _gravity, ForceMode.Acceleration);
        }

        void Update()
        {
            if (_done || Time.time < _endTime) return;
            if (Current == State.Flying) Current = State.Missed;
            _done = true;
            OnDone?.Invoke(this);
            Destroy(gameObject);
        }
    }
}
