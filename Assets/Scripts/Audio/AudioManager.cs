using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Audio Sources")]
    public AudioSource moveAudioSource;
    public AudioSource gameAudioSource;

    [Header("Move Sounds")]
    public AudioClip moveSound;
    public AudioClip captureSound;
    public AudioClip castlingSound;
    public AudioClip promotionSound;

    [Header("Game State Sounds")]
    public AudioClip checkSound;
    public AudioClip checkmateSound;
    public AudioClip stalemateSound;
    public AudioClip gameStartSound;

    [Header("UI Sounds")]
    public AudioClip buttonClickSound;
    public AudioClip pieceSelectSound;
    public AudioClip pieceDeselectSound;

    [Header("Audio Settings")]
    [Range(0f, 1f)]
    public float masterVolume = 1f;
    [Range(0f, 1f)]
    public float moveVolume = 0.7f;
    [Range(0f, 1f)]
    public float gameVolume = 0.8f;
    [Range(0f, 1f)]
    public float uiVolume = 0.6f;

    void Awake()
    {
        // Singleton pattern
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

    void Start()
    {
        // Set initial volumes
        UpdateVolumes();
    }

    public void UpdateVolumes()
    {
        if (moveAudioSource != null)
            moveAudioSource.volume = masterVolume;

        if (gameAudioSource != null)
            gameAudioSource.volume = masterVolume;
    }

    #region Move Sounds
    public void PlayMoveSound()
    {
        PlayMoveClip(moveSound, moveVolume);
    }

    public void PlayCaptureSound()
    {
        PlayMoveClip(captureSound, moveVolume);
    }

    public void PlayCastlingSound()
    {
        PlayMoveClip(castlingSound, moveVolume);
    }

    public void PlayPromotionSound()
    {
        PlayMoveClip(promotionSound, moveVolume);
    }

    private void PlayMoveClip(AudioClip clip, float volume)
    {
        if (moveAudioSource != null && clip != null)
        {
            moveAudioSource.pitch = Random.Range(0.95f, 1.05f); // Slight pitch variation
            moveAudioSource.PlayOneShot(clip, volume * masterVolume);
        }
    }
    #endregion

    #region Game State Sounds
    public void PlayCheckSound()
    {
        PlayGameClip(checkSound, gameVolume);
    }

    public void PlayCheckmateSound()
    {
        PlayGameClip(checkmateSound, gameVolume);
    }

    public void PlayStalemateSound()
    {
        PlayGameClip(stalemateSound, gameVolume);
    }

    public void PlayGameStartSound()
    {
        PlayGameClip(gameStartSound, gameVolume);
    }

    private void PlayGameClip(AudioClip clip, float volume)
    {
        if (gameAudioSource != null && clip != null)
        {
            gameAudioSource.PlayOneShot(clip, volume * masterVolume);
        }
    }
    #endregion

    #region UI Sounds
    public void PlayButtonClickSound()
    {
        PlayUIClip(buttonClickSound, uiVolume);
    }

    public void PlayPieceSelectSound()
    {
        PlayUIClip(pieceSelectSound, uiVolume);
    }

    public void PlayPieceDeselectSound()
    {
        PlayUIClip(pieceDeselectSound, uiVolume);
    }

    private void PlayUIClip(AudioClip clip, float volume)
    {
        if (gameAudioSource != null && clip != null)
        {
            gameAudioSource.PlayOneShot(clip, volume * masterVolume);
        }
    }
    #endregion

    #region Volume Control
    public void SetMasterVolume(float volume)
    {
        masterVolume = Mathf.Clamp01(volume);
        UpdateVolumes();
    }

    public void SetMoveVolume(float volume)
    {
        moveVolume = Mathf.Clamp01(volume);
    }

    public void SetGameVolume(float volume)
    {
        gameVolume = Mathf.Clamp01(volume);
    }

    public void SetUIVolume(float volume)
    {
        uiVolume = Mathf.Clamp01(volume);
    }
    #endregion
}