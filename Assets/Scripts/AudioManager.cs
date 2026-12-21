using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }
    
    [Header("SFX")]
    [SerializeField] private AudioSource sfxSource;

    [Header("Common Clips")]
    [SerializeField] private AudioClip shootClip;
    [SerializeField] private AudioClip hitClip;
    [SerializeField] private AudioClip enemyDeathClip;
    [SerializeField] private AudioClip playerDamageClip;
    [SerializeField] private AudioClip playerDeathClip;
    [SerializeField] private AudioClip jumpClip;
    [SerializeField] private AudioClip landClip;
    [SerializeField] private AudioClip slideClip;
    [SerializeField] private AudioClip dashClip;
    [SerializeField] private AudioClip waveStartClip;
    [SerializeField] private AudioClip waveEndClip;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void PlaySFX(AudioClip clip, float volume = 1f)
    {
        if (clip != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(clip, volume);
        }
    }

    public void PlaySFXAtPoint (AudioClip clip, Vector3 position, float volume = 1f)
    {
        if (clip != null)
        {
            AudioSource.PlayClipAtPoint(clip, position, volume);
        }
    }

    public void PlayShoot() => PlaySFX(shootClip, 0.3f);
    public void PlayHit() => PlaySFX(hitClip);
    public void PlayEnemyDeath() => PlaySFX(enemyDeathClip);
    public void PlayPlayerDamage() => PlaySFX(playerDamageClip);
    public void PlayPlayerDeath() => PlaySFX(playerDeathClip);
    public void PlayJump() => PlaySFX(jumpClip);
    public void PlayLand() => PlaySFX(landClip);
    public void PlaySlide() => PlaySFX(slideClip);
    public void PlayDash() => PlaySFX(dashClip);
    public void PlayWaveStart() => PlaySFX(waveStartClip);
    public void PlayWaveEnd() => PlaySFX(waveEndClip);
}
