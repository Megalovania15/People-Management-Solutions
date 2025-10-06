using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    public void CloseApplication(GameObject applicationToClose)
    { 
        applicationToClose.SetActive(false);
    }

    public void OpenApplication(GameObject applicationToOpen)
    {
        applicationToOpen.SetActive(true);
    }

    public void NextScene(string sceneName)
    { 
        SceneManager.LoadScene(sceneName);
    }

    public void ExitApplication()
    {
        Application.Quit();
    }
}
