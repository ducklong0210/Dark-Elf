// AudioManager: Bộ quản lý âm thanh trung tâm cho toàn bộ game (nhạc nền, âm thanh SFX hiệu ứng, âm lượng)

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
            // Nếu có một AudioManager khác được sinh ra ở Scene mới, kiểm tra xem nhạc nền của Scene đó có khác không
            if (this.musicClip != null && this.musicClip != instance.audioSource.clip)
            {
                // Nếu khác, đổi nhạc nền của AudioManager độc bản sang bài nhạc mới này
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
    // Phát âm thanh hiệu ứng (SFX) một lần duy nhất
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

    // Điều chỉnh âm lượng nhạc nền (Music) và lưu lại
    public void SetMusicVolume(float volume)
    {
        // Sử dụng công thức chuyển đổi tuyến tính sang Logarithmic Decibel (dB) vì tai người nghe âm thanh theo thang logarit.
        // Giá trị Volume từ thanh trượt (0.0001 -> 1.0) chuyển thành dB từ (-80dB -> 0dB)
        mainMixer.SetFloat("MusicVolume", Mathf.Log10(volume) * 20);

        // Lưu giá trị âm lượng vào PlayerPrefs trên thiết bị để giữ cấu hình cho lần chơi sau
        PlayerPrefs.SetFloat("MusicVolume", volume);
        PlayerPrefs.Save();
    }

    // Điều chỉnh âm lượng hiệu ứng (VFX) và lưu lại
    public void SetVFXVolume(float volume)
    {
        // Chuyển đổi tuyến tính sang Logarithmic Decibel (dB) tương tự nhạc nền
        mainMixer.SetFloat("VFXVolume", Mathf.Log10(volume) * 20);

        // Lưu cấu hình âm lượng VFX
        PlayerPrefs.SetFloat("VFXVolume", volume);
        PlayerPrefs.Save();
    }

    private void LoadSettings()
    {
        // Load Music
        float musicVol = PlayerPrefs.GetFloat("MusicVolume", 0.25f); // Mặc định 0.75 nếu chưa có dữ liệu
        SetMusicVolume(musicVol);

        // Load VFX
        float vfxVol = PlayerPrefs.GetFloat("VFXVolume", 0.25f);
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