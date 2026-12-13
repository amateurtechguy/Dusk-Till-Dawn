using UnityEngine;
using UnityEngine.SceneManagement;
public class MainMenu : MonoBehaviour
{
    public void Back()
    {
        SceneManager.LoadSceneAsync("MainMenu");
    }
}
