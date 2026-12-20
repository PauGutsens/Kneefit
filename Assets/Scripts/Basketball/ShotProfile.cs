using UnityEngine;

namespace KneeFit.Basketball
{
    [CreateAssetMenu(menuName = "KneeFit/Basquet/Shot Profile", fileName = "ShotProfile")]
    public class ShotProfile : ScriptableObject
    {
        [Range(0f, 1f)] public float aimAssist = 1f;

        [Range(0f, 1f)] public float arcAssist = 1f;

        [Range(0f, 1f)] public float powerAssist = 1f;

        [Range(0f, 1f)] public float maxPowerError = 0.2f;

        [Range(0.5f, 3f)] public float handSpeedMultiplier = 1.5f;

        [Range(30f, 75f)] public float idealAngle = 60f;
    }
}
