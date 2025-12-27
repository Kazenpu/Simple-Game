using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("BGM")]
    public AudioSource audioSource;
    public AudioClip bgmMusic;
    public AudioClip buttonSound;
    
    [Header("Item Sound")]
    public AudioClip coinSound;
    public AudioClip keySound;
    public AudioClip heartSound;
    
    [Header("Player Sound")]
    public AudioClip jumpSound;
    public AudioClip moveSound;
    public AudioClip hurtSound;
    public AudioClip pickupSound;
    public AudioClip deathSound;

    [Header("Ship Sound")]
    public AudioClip shotSound;
    public AudioClip explosionSound;
    
    [Range(0f, 1f)]
    public float currentVolume = 1f;

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
    
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            audioSource.volume = 1f;
            Debug.Log("Volume = 1");
        }

        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            audioSource.volume = 0.2f;
            Debug.Log("Volume = 0.2");
        }
    }


    void Start()
    {
        audioSource.volume = currentVolume;
        PlayBGM();
    }

    public void SetBGMVolume(float value)
    {
        currentVolume = value;
        audioSource.volume = currentVolume;
    }

    void PlayBGM()
    {
        if (audioSource == null || bgmMusic == null) return;

        audioSource.clip = bgmMusic;
        audioSource.loop = true;
        audioSource.Play();
    }

    public void CoinSound()
    {
        if (coinSound == null) return;
        audioSource.PlayOneShot(coinSound);
    }

    public void KeySound()
    {
        if (keySound == null) return;
        audioSource.PlayOneShot(keySound);
    }

    public void HeartSound()
    {
        if (heartSound == null) return;
        audioSource.PlayOneShot(heartSound);
    }

    public void JumpSound()
    {
        if (jumpSound == null) return;
        audioSource.PlayOneShot(jumpSound);
    }
    
    public void PickSound()
    {
        if (pickupSound == null) return;
        audioSource.PlayOneShot(pickupSound);
    }
    
    public void HurtSound()
    {
        if (hurtSound == null) return;
        audioSource.PlayOneShot(hurtSound);
    }
    
    public void MoveSound()
    {
        if (moveSound == null) return;
        audioSource.PlayOneShot(moveSound);
    }

    public void ButtonSound()
    {
        if (buttonSound == null) return;
        audioSource.PlayOneShot(buttonSound);
    }

    public void Die()
    {
        if (deathSound == null) return;
        audioSource.PlayOneShot(deathSound);
    }

    public void ShotSound()
    {
        if (shotSound == null) return;
        audioSource.PlayOneShot(shotSound);
    }

    public void ExplosionSound()
    {
        if (explosionSound  == null) return;
        audioSource.PlayOneShot(explosionSound);
    }
}