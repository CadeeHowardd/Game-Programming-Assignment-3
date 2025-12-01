using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioController : MonoBehaviour
{
    public static AudioController Instance { get; private set; }

    [SerializeField] private AudioSource[] musicList;
    [SerializeField] private AudioSource[] sfxList;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void Start()
    {
        PlayMusic(0);
    }

    public void PlayMusic(int index)
    {
        foreach (var music in musicList)
        {
            if (music != null)
                music.Stop();
        }

        if (index >= 0 && index < musicList.Length && musicList[index] != null)
        {
            musicList[index].Play();
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode) {
    switch (scene.name) {
        case "Main Menu":
            PlayMusic(0); // index for main menu music
            break;
        case "Level Select":
            PlayMusic(1); // index for level select music
            break;
        case "THEBOSSGAME":
            PlayMusic(2); // index for gameplay music
            break;
        case "Level2":
                PlayMusic(2); // index for gameplay music
                break;
        }
}

    public void PlaySFX(int index)
    {
        if (index >= 0 && index < sfxList.Length && sfxList[index] != null)
        {
            sfxList[index].Play();
        }
    }

    public void StopAllMusic()
    {
        foreach (var music in musicList)
        {
            if (music != null)
                music.Stop();
        }
    }
}