using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace KneeFit.Core
{
    public class SceneLoader : MonoBehaviour
    {
        [SerializeField] float _delay = 5f;

        public void Load(string scene) => SceneManager.LoadScene(scene);

        public void LoadAfterDelay(string scene) => StartCoroutine(LoadLater(scene));

        IEnumerator LoadLater(string scene)
        {
            yield return new WaitForSeconds(_delay);
            Load(scene);
        }
    }
}
