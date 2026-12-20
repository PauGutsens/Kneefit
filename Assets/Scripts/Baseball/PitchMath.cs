using UnityEngine;

namespace KneeFit.Baseball
{
    public static class PitchMath
    {
        public const float ForwardReach = 0.35f;

        public static Vector3 LaunchVelocity(Vector3 from, Vector3 to, float flightTime, float gravity) =>
            (to - from) / flightTime + 0.5f * gravity * flightTime * Vector3.up;

        public static float ArcGravity(float arcHeight, float flightTime) => 8f * arcHeight / (flightTime * flightTime);

        public static Vector3 Target(Vector3 headFlat, Vector3 forwardFlat, float tiptoeHeight, float heightAbove, float lateral)
        {
            Vector3 forward = forwardFlat.normalized;
            Vector3 right = Vector3.Cross(Vector3.up, forward);
            Vector3 p = headFlat + forward * ForwardReach + right * lateral;
            p.y = tiptoeHeight + heightAbove;
            return p;
        }
    }
}
