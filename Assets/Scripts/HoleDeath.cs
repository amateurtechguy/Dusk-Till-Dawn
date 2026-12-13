
using UnityEngine;
using UnityEngine.SceneManagement;
public class HoleDeath : MonoBehaviour
{
    public string deathScene = "Death";
    bool triggered;
    void OnTriggerEnter(Collider other)
    {
        if (triggered)
            return;

        if (other.CompareTag("Player") || other.transform.root.CompareTag("Player"))
        {
            triggered = true;
            SceneManager.LoadSceneAsync("Death");
        }
    }
}
