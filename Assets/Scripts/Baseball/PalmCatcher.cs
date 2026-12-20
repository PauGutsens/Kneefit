using System;
using Oculus.Interaction;
using Oculus.Interaction.Input;
using UnityEngine;
using UnityEngine.Events;

namespace KneeFit.Baseball
{
    [RequireComponent(typeof(SphereCollider), typeof(Rigidbody))]
    public class PalmCatcher : MonoBehaviour
    {
        [SerializeField, Interface(typeof(IHand))] UnityEngine.Object _hand;

        [SerializeField] bool _flipPalm;

        public UnityEvent OnRejected;

        public Func<bool> OnTiptoe = () => false;

        IHand _iHand;
        SphereCollider _sphere;

        public float Radius
        {
            get => _sphere.radius;
            set => _sphere.radius = value;
        }

        Vector3 PalmNormal => transform.rotation *
            (_iHand.Handedness == Handedness.Left ? Constants.LeftPalmar : Constants.RightPalmar) * (_flipPalm ? -1f : 1f);

        void Awake()
        {
            _iHand = _hand as IHand;
            _sphere = GetComponent<SphereCollider>();
            _sphere.isTrigger = true;
            Rigidbody rb = GetComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity = false;
        }

        void Update()
        {
            Pose palm = default;
            bool tracked = _iHand != null && _iHand.IsTrackedDataValid && _iHand.GetJointPose(HandJointId.HandPalm, out palm);
            _sphere.enabled = tracked;
            if (tracked) transform.SetPositionAndRotation(palm.position, palm.rotation);
        }

        void OnTriggerEnter(Collider other)
        {
            BaseballBall ball = other.attachedRigidbody != null ? other.attachedRigidbody.GetComponent<BaseballBall>() : null;
            if (ball == null || ball.Current != BaseballBall.State.Flying) return;

            if (CatchRules.CanCatch(true, ball.Rejected, OnTiptoe()))
            {
                ball.Catch(transform, PalmNormal);
            }
            else if (!ball.Rejected)
            {
                ball.Reject(transform.position);
                OnRejected?.Invoke();
            }
        }
    }
}
