using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class BGMManager : MonoBehaviour
{
    public static BGMManager Instance;

    public AudioSource audioSource;

    public List<AudioClip> menuBGMList;
    public List<AudioClip> gameBGMList;

    [Header("GameOver 효과음")]
    public AudioClip gameOverClip1;
    public AudioClip gameOverClip2;
    public AudioClip roarClip;

    private string currentScene = "";
    private bool hasPlayedGameOver = false;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.loop = false;
            audioSource.playOnAwake = false;
            audioSource.volume = PlayerPrefs.GetFloat("BGMVolume", 1.0f);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void Start()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        PlayRandomBGM(SceneManager.GetActiveScene().name);
    }

    void Update()
    {
        if (!audioSource.isPlaying && !hasPlayedGameOver)
        {
            PlayRandomBGM(currentScene);
        }
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        hasPlayedGameOver = false;
        PlayRandomBGM(scene.name);
    }

    void PlayRandomBGM(string sceneName)
    {
        currentScene = sceneName;

        if (sceneName == "GameScene")
        {
            audioSource.clip = gameBGMList[Random.Range(0, gameBGMList.Count)];
        }
        else
        {
            audioSource.clip = menuBGMList[Random.Range(0, menuBGMList.Count)];
        }

        audioSource.Play();
    }

    public void SetVolume(float volume)
    {
        audioSource.volume = volume;
        PlayerPrefs.SetFloat("BGMVolume", volume);
    }

    public void PlayGameOverBGM()
    {
        if (hasPlayedGameOver) return;
        hasPlayedGameOver = true;

        audioSource.Stop();

        // 랜덤 GameOver 효과음 재생
        AudioClip selectedClip = Random.value > 0.5f ? gameOverClip1 : gameOverClip2;
        audioSource.PlayOneShot(selectedClip);

        // 포효 효과음 반복 시작 (즉시 1회 + 3초 간격 반복)
        if (roarClip != null)
        {
            PlayRoar(); // 즉시 1회
            InvokeRepeating(nameof(PlayRoar), 3f, 3f); // 3초 간격 반복
        }
    }

    private void PlayRoar()
    {
        if (roarClip != null)
        {
            audioSource.PlayOneShot(roarClip);
        }
    }

    public void StopGameOverSound()
{
    CancelInvoke(nameof(PlayRoar));  // 포효 반복 중지
    audioSource.Stop();             // 현재 재생 중인 사운드 중지
}

}
