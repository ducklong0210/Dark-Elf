using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    //tạo biến lưu trữ audio source
    
    public AudioSource audioSource;
    public AudioSource vfxmusicSource;
    public AudioMixer mainMixer;
    public AudioSource playerRunning;
    // tạo biến lưu trữ audio clip

    public AudioClip musicClip;
    public AudioClip coinClip;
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
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // audioSource = GetComponent<AudioSource>();
        audioSource.clip = musicClip;
        audioSource.Play();
        
        LoadSettings();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void StartRunPlayer()
    {
        if(!playerRunning.isPlaying){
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
        vfxmusicSource.PlayOneShot(clip);// được phép đè lên nhau
    }

    public void SetMusicVolume(float volume)
    {
        mainMixer.SetFloat("MusicVolume", Mathf.Log10(volume) * 20);
        PlayerPrefs.SetFloat("MusicVolume", volume);
        
    }

    public void SetVFXVolume(float volume)
    {
        mainMixer.SetFloat("VFXVolume", Mathf.Log10(volume) * 20);
        PlayerPrefs.SetFloat("VFXVolume", volume);
    }

    private void LoadSettings()
    {
        if (PlayerPrefs.HasKey("MusicVolume"))
        {
            mainMixer.SetFloat("MusicVolume", PlayerPrefs.GetFloat("MusicVolume"));
        }

        if (PlayerPrefs.HasKey("VFXVolume"))
        {
            mainMixer.SetFloat("VFXVolume", PlayerPrefs.GetFloat("VFXVolume"));
        }
    }
    
}
