using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitToCave : MonoBehaviour
{
    private bool canExit = false;

    public void AllowExit()
    {
        canExit = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (canExit && other.CompareTag("Player"))
        {
            SceneManager.LoadScene("CaveScene");
        }
    }
}
