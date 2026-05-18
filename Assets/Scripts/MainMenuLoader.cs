using UnityEngine;
using UnityEngine.SceneManagement; 

public class MainMenuLoader : MonoBehaviour
{
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    // Этот метод мы привяжем к вашей кнопке RetryBTN
    public void LoadMainMenu()
    {
        SceneManager.LoadScene(mainMenuSceneName);
    }
}
