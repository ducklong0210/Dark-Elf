using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    //tạo biến lưu trữ audio source
    public AudioSource audioSource;
    public AudioSource vfxmusicSource;
    public AudioMixer mainMixer;
    public AudioSource playerRunning;

    // tạo biến lưu trữ audio clip
    public AudioClip musicClip;
    public AudioClip coinClip;
    public AudioClip clipToButton;

    // audio player
    public AudioClip playerHurtClip;
    public AudioClip playerAttackClip;
    public AudioClip playerDeathClip;
    public AudioClip playerJumpClip;
    public AudioClip playerRunClip;

    // audio enemy
    public AudioClip enemyAttackClip;
    public AudioClip enemyHurtClip;
    public AudioClip enemyDeathClip;
    public AudioClip enemyThrowingClip;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            if (this.musicClip != null && this.musicClip != instance.audioSource.clip)
            {
                instance.ChangeBackgroundMusic(this.musicClip);
            }

            Destroy(gameObject);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (audioSource.clip != musicClip)
        {
            // audioSource = GetComponent<AudioSource>();
            audioSource.clip = musicClip;
            audioSource.Play();
        }
        
        LoadSettings();
    }


    public void StartRunPlayer()
    {
        if (!playerRunning.isPlaying)
        {
            playerRunning.clip = playerRunClip;
            playerRunning.Play();
            playerRunning.loop = true;
        }
    }

    public void StopRunPlayer()
    {
        playerRunning.Stop();
    }

    // gọi để phát hiệu ứng âm thanh
    public void PlaySFX(AudioClip clip)
    {
        if (clip == null) return;
        vfxmusicSource.PlayOneShot(clip); // được phép đè lên nhau
    }

    public void ChangeBackgroundMusic(AudioClip clipNew)
    {
        audioSource.Stop();
        audioSource.clip = clipNew;
        audioSource.Play();
    }

    public void SetMusicVolume(float volume)
    {
        mainMixer.SetFloat("MusicVolume", Mathf.Log10(volume) * 20);
        PlayerPrefs.SetFloat("MusicVolume", volume);
        PlayerPrefs.Save();
    }

    public void SetVFXVolume(float volume)
    {
        mainMixer.SetFloat("VFXVolume", Mathf.Log10(volume) * 20);
        PlayerPrefs.SetFloat("VFXVolume", volume);
        PlayerPrefs.Save();
    }

    private void LoadSettings()
    {
        // Load Music
        float musicVol = PlayerPrefs.GetFloat("MusicVolume", 0.75f); // Mặc định 0.75 nếu chưa có dữ liệu
        SetMusicVolume(musicVol);

        // Load VFX
        float vfxVol = PlayerPrefs.GetFloat("VFXVolume", 0.75f);
        SetVFXVolume(vfxVol);
    }

    public void PauseGame()
    {
        if (audioSource.isPlaying)
            audioSource.Pause();
    }

    public void ResumGame()
    {
        audioSource.UnPause();
    }
}