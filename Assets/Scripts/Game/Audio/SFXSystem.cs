using UnityEngine;

public class SFXSystem : MonoBehaviour
{
    [SerializeField] private float soundCooldown;
    private float lastPlayTime;

    [SerializeField] private AudioClip enemySound;

    public void PlayUniqueSound(AudioClip sound)
    {
        if (Time.time - lastPlayTime < soundCooldown) return;

        lastPlayTime = Time.time;
        audioSource.pitch = Random.Range(0.85f, 1.15f);
        audioSource.PlayOneShot(sound);
    }

    public void PlayEnemySound()
    {
        if (Time.time - lastPlayTime < soundCooldown) return;

        lastPlayTime = Time.time;
        audioSource.pitch = Random.Range(0.85f, 1.15f);
        audioSource.PlayOneShot(enemySound);
    }

    #region KOHCTAHT's
    private AudioSource audioSource;

    public static SFXSystem instance;
    void Awake()
    {
        instance = this;

        audioSource = GetComponent<AudioSource>();
    }
    #endregion
}
