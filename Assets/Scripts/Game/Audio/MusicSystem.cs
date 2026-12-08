using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MusicSystem : MonoBehaviour
{
    [SerializeField] private List<AudioClip> playlist = new List<AudioClip>();

    [SerializeField] private List<AudioClip> bossTracks = new List<AudioClip>();

    [SerializeField] private float fadeDuration;

    private AudioSource audioSource;
    private int currentTrackIndex;
    [HideInInspector] public bool isBossTrack;
    private Coroutine fadeCoroutine;

    void Start()
    {
        PlayTrack(currentTrackIndex);
    }

    void Update()
    {
        if (isBossTrack) return;

        if (!audioSource.isPlaying)
        {
            currentTrackIndex = (currentTrackIndex + 1) % playlist.Count;
            PlayTrack(currentTrackIndex);

            if (isBossTrack)
            {
                isBossTrack = false;
            }
        }
    }

    private void PlayTrack(int index)
    {
        audioSource.clip = playlist[index];
        audioSource.Play();
    }

    public void StartBossTrack(int index)
    {
        isBossTrack = true;

        TransitionToTrack(bossTracks[index]);
    }

    private void TransitionToTrack(AudioClip newClip)
    {
        if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);
        fadeCoroutine = StartCoroutine(FadeTrackRoutine(newClip));

    }

    private IEnumerator FadeTrackRoutine(AudioClip newClip)
    {
        float startVolume = audioSource.volume;

        for (float t = 0; t < fadeDuration; t += Time.unscaledDeltaTime)
        {
            audioSource.volume = Mathf.Lerp(startVolume, 0f, t / fadeDuration);
            yield return null;
        }
        audioSource.volume = 0f;

        audioSource.clip = newClip;
        audioSource.Play();

        for (float t = 0; t < fadeDuration; t += Time.unscaledDeltaTime)
        {
            audioSource.volume = Mathf.Lerp(0f, startVolume, t / fadeDuration);
            yield return null;
        }
        audioSource.volume = startVolume;
    }

    #region KOHCTAHT's
    public static MusicSystem instance;
    void Awake()
    {
        instance = this;

        audioSource = GetComponent<AudioSource>();
    }
    #endregion
}
