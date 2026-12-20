using UnityEngine;

namespace KneeFit.Basketball
{
    public class StandUpMeter : MonoBehaviour
    {
        [SerializeField] StandUpDetector _detector;
        [SerializeField] Transform _fill;
        [SerializeField] Renderer _fillRenderer;
        [SerializeField] Color _charging = new(1f, 0.75f, 0.1f);
        [SerializeField] Color _ready = new(0.2f, 0.9f, 0.3f);
        [SerializeField] Color _sitDown = new(0.3f, 0.6f, 1f);

        float _fullHeight;

        void Awake() => _fullHeight = _fill.localScale.y;

        void Update()
        {
            float fill = _detector.Armed ? Mathf.Clamp01(_detector.Progress / _detector.TargetProgress) : 1f;
            Vector3 s = _fill.localScale;
            _fill.localScale = new Vector3(s.x, Mathf.Max(0.001f, fill * _fullHeight), s.z);
            _fillRenderer.material.color = !_detector.Armed ? _sitDown : _detector.ReadyToThrow ? _ready : _charging;
        }
    }
}
