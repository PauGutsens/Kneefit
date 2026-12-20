using UnityEngine;

namespace KneeFit.Basketball
{
    [RequireComponent(typeof(Collider))]
    public class HoopTrigger : MonoBehaviour
    {
        void OnTriggerEnter(Collider other)
        {
            Rigidbody rb = other.attachedRigidbody;
            if (rb == null || rb.linearVelocity.y >= 0f) return;
            if (rb.TryGetComponent(out BasketBall ball)) ball.TryScore();
        }
    }
}
