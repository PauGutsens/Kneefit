using TMPro;
using UnityEngine;

namespace KneeFit.Core
{
    public class TutorialPanel : MonoBehaviour
    {
        [SerializeField] Transform _head;
        [SerializeField] GameObject _panel;
        [SerializeField] TMP_Text _text;
        [SerializeField] float _distance = 0.8f;
        [SerializeField] float _heightOffset = -0.15f;
        [SerializeField] float _followSpeed = 3f;

        void Start()
        {
            Material m = _text.fontMaterial;
            m.SetFloat("unity_GUIZTestMode", (float)UnityEngine.Rendering.CompareFunction.Always);
            m.renderQueue = 4000;
        }

        public void Show(string text)
        {
            bool wasHidden = !_panel.activeSelf;
            _panel.SetActive(text.Length > 0);
            if (text.Length == 0) return;
            bool changed = _text.text != text;
            if (changed) _text.text = text;
            Follow(snap: changed || wasHidden);
        }

        void Follow(bool snap)
        {
            Vector3 target = _head.position + _head.forward * _distance + Vector3.up * _heightOffset;
            Transform t = _panel.transform;
            t.position = snap ? target : Vector3.Lerp(t.position, target, _followSpeed * Time.deltaTime);
            t.rotation = Quaternion.LookRotation(t.position - _head.position);
        }
    }
}
