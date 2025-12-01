using UnityEngine;

public class PauseManager : MonoBehaviour
{
    public GameObject pauseScreen;
    public GameObject optionsScreen;

    private bool isPaused = false;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused) ResumeGame();
            else PauseGame();
        }
    }

    public void PauseGame()
    {
        pauseScreen.SetActive(true);
        Time.timeScale = 0f;   // freeze game
        isPaused = true;
    }

    public void ResumeGame()
    {
        pauseScreen.SetActive(false);
        Time.timeScale = 1f;   // resume game
        isPaused = false;
    }

    public void GoToOptions()
    {
        // Load options menu scene or open options UI
        pauseScreen.SetActive(false);
        optionsScreen.SetActive(true);
    }

    public void BackToPause()
    {
        optionsScreen.SetActive(false);
        pauseScreen.SetActive(true);

    }

    public void GoToLevelSelect()
    {
        // Load level select scene
    }

    public void GoToMainMenu()
    {
        // Load main menu scene
    }
}