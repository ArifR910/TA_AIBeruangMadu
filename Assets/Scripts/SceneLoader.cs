using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public void LoadToScene(int sceneIndex)
    {
        SceneManager.LoadScene(sceneIndex);
    }
}
