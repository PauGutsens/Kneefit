using System.Collections;
using UnityEngine;

namespace KneeFit.Basketball
{
    public class PlayerTeleport : MonoBehaviour
    {
        [SerializeField] Transform _rig;
        [SerializeField] Transform _head;
        [SerializeField] Transform _hoop;
        [SerializeField] float _fadeTime = 0.4f;

        public IEnumerator MoveTo(Transform spot)
        {
            yield return Fade(0f, 1f);
            Place(spot.position);
            yield return Fade(1f, 0f);
        }

        void Place(Vector3 spot)
        {
            Vector3 toHoop = _hoop.position - spot;
            toHoop.y = 0f;
            _rig.rotation = Quaternion.LookRotation(toHoop);

            Vector3 headOffset = _head.position - _rig.position;
            headOffset.y = 0f;
            _rig.position = new Vector3(spot.x - headOffset.x, _rig.position.y, spot.z - headOffset.z);
        }

        IEnumerator Fade(float from, float to)
        {
            OVRScreenFade fade = OVRScreenFade.instance;
            if (fade == null) yield break;
            for (float t = 0f; t < _fadeTime; t += Time.deltaTime)
            {
                fade.SetExplicitFade(Mathf.Lerp(from, to, t / _fadeTime));
                yield return null;
            }
            fade.SetExplicitFade(to);
        }
    }
}
