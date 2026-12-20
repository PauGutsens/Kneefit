using UnityEngine;

namespace KneeFit.Baseball
{
    [CreateAssetMenu(menuName = "KneeFit/Beisbol/Pitch Profile", fileName = "PitchProfile")]
    public class PitchProfile : ScriptableObject
    {
        public bool throwWhenOnTiptoe;
        [Min(0.5f)] public float flightTime = 1.8f;
        [Min(0.05f)] public float arcHeight = 0.6f;
        [Min(0f)] public float lateralSpread = 0.15f;
        public float heightAboveTiptoe = 0.25f;
        [Min(0.02f)] public float catchRadius = 0.08f;
    }
}
