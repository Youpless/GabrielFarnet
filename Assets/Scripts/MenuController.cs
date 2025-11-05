using UnityEngine;

public class MenuController : MonoBehaviour
{
    public void OnStartButtonClicked()
    {
        GameManager.Instance.StartGame();
    }

    public void OnResumeButtonClicked()
    {
        GameManager.Instance.ResumeGame();
    }

    public void OnRestartButtonClicked()
    {
        GameManager.Instance.RestartGame();
    }

    public void OnMainMenuButtonClicked()
    {
        GameManager.Instance.LoadMainMenu();
    }

    public void OnQuitButtonClicked()
    {
        GameManager.Instance.QuitGame();
    }
}
