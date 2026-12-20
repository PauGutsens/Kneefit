using UnityEngine;

namespace KneeFit.Basketball
{
    public static class ShotAssist
    {
        static bool TryRequiredSpeed(float d, float h, float angleDeg, float gravity, out float speed)
        {
            float rad = angleDeg * Mathf.Deg2Rad;
            float cos = Mathf.Cos(rad);
            float denom = 2f * cos * cos * (d * Mathf.Tan(rad) - h);
            speed = denom > 0f ? Mathf.Sqrt(gravity * d * d / denom) : 0f;
            return denom > 0f;
        }

        public static Vector3 Assisted(Vector3 hand, Vector3 from, Vector3 to, float gravity, ShotProfile p)
        {
            Vector3 toTarget = to - from;
            float h = toTarget.y;
            toTarget.y = 0f;
            float d = toTarget.magnitude;
            if (d < 0.01f) return hand;

            Vector3 handFlat = new Vector3(hand.x, 0f, hand.z);
            float targetYaw = Mathf.Atan2(toTarget.x, toTarget.z) * Mathf.Rad2Deg;
            float handYaw = handFlat.sqrMagnitude > 1e-6f ? Mathf.Atan2(hand.x, hand.z) * Mathf.Rad2Deg : targetYaw;
            float handPitch = Mathf.Atan2(hand.y, handFlat.magnitude) * Mathf.Rad2Deg;
            float handSpeed = hand.magnitude * p.handSpeedMultiplier;

            float yaw = Mathf.LerpAngle(handYaw, targetYaw, p.aimAssist);
            float pitch = Mathf.Clamp(Mathf.Lerp(handPitch, p.idealAngle, p.arcAssist), 0f, 85f);
            float speed = handSpeed;
            if (TryRequiredSpeed(d, h, pitch, gravity, out float needed))
            {
                float error = (handSpeed / needed - 1f) * (1f - p.powerAssist);
                speed = needed * (1f + Mathf.Clamp(error, -p.maxPowerError, p.maxPowerError));
            }

            return Quaternion.Euler(-pitch, yaw, 0f) * Vector3.forward * speed;
        }

        public static float ForwardSpeed(Vector3 hand, Vector3 from, Vector3 to)
        {
            Vector3 dir = to - from;
            dir.y = 0f;
            hand.y = 0f;
            return dir.sqrMagnitude < 1e-4f ? 0f : Vector3.Dot(hand, dir.normalized);
        }
    }
}
