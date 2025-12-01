using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.Audio;

public class UIController : MonoBehaviour
{
    public static UIController Instance { get; private set; }

    [Header("Screens")]
    [SerializeField] private GameObject pauseScreen;
    [SerializeField] private GameObject optionsScreen;

    [Header("Audio")]
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private AudioMixer mainMixer;

    [Header("Scene Names")]
    [SerializeField] private string mainMenuScene = "Main Menu";
    [SerializeField] private string levelSelectScene = "Level Select";

    private bool isPaused = false;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        if (pauseScreen != null) pauseScreen.SetActive(false);
        if (optionsScreen != null) optionsScreen.SetActive(false);

        if (musicSlider != null)
        {
            musicSlider.onValueChanged.AddListener(SetMusicLevel);
            musicSlider.value = 0.75f;
        }
        if (sfxSlider != null)
        {
            sfxSlider.onValueChanged.AddListener(SetSFXLevel);
            sfxSlider.value = 0.75f;
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (optionsScreen != null && optionsScreen.activeSelf)
            {
                CloseOptions();
            }
            else if (isPaused)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }
    }

    public void Pause()
    {
        isPaused = true;
        Time.timeScale = 0f;
        if (pauseScreen != null) pauseScreen.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Resume()
    {
        isPaused = false;
        Time.timeScale = 1f;
        if (pauseScreen != null) pauseScreen.SetActive(false);
        if (optionsScreen != null) optionsScreen.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void OpenOptions()
    {
        if (pauseScreen != null) pauseScreen.SetActive(false);
        if (optionsScreen != null) optionsScreen.SetActive(true);
    }

    public void CloseOptions()
    {
        if (optionsScreen != null) optionsScreen.SetActive(false);
        if (pauseScreen != null) pauseScreen.SetActive(true);
    }

    public void LevelSelect()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(levelSelectScene);
    }

    public void MainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuScene);
    }

    public void SetMusicLevel(float value)
    {
        if (mainMixer != null)
        {
            float dB = value > 0.0001f ? Mathf.Log10(value) * 20 : -80f;
            mainMixer.SetFloat("MusicVolume", dB);
        }
    }

    public void SetSFXLevel(float value)
    {
        if (mainMixer != null)
        {
            float dB = value > 0.0001f ? Mathf.Log10(value) * 20 : -80f;
            mainMixer.SetFloat("SFXVolume", dB);
        }
    }
}