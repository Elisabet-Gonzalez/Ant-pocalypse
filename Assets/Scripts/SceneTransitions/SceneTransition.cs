using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransition : MonoBehaviour
{
    private int index = 0;
    public void StartGame()
    {
        SceneManager.LoadSceneAsync(index + 1);
    }

    public void GoBack()
    {
        SceneManager.LoadSceneAsync(index - 1);
    }
    public void QuitGame()
    {
        Application.Quit();
        print("I exited");
    }
}
