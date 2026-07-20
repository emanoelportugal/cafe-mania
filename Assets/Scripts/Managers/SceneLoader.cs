using UnityEngine;
using UnityEngine.SceneManagement;

namespace CafeGame.Managers
{
    public sealed class SceneLoader : MonoBehaviour
    {
        public void LoadScene(string sceneName) => SceneManager.LoadScene(sceneName);
        public AsyncOperation LoadSceneAsync(string sceneName) => SceneManager.LoadSceneAsync(sceneName);
    }
}
