using System.Collections;
using UnityEngine;

public class SwingAnim : MonoBehaviour
{
    public SpriteRenderer[] sr;
    private MaterialPropertyBlock _mpb;
    private static readonly int ArcAngleID = Shader.PropertyToID("_ArcAngle");

    public void SlashAnim(float fadeTime)
    {
        for (int i = 0; i < sr.Length; i++)
        {
            StartCoroutine(SlashRoutine(fadeTime, sr[i]));
        }
    }

    IEnumerator SlashRoutine(float duration, SpriteRenderer sr)
    {
        float elapsed = 0;
        _mpb = new MaterialPropertyBlock();

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float progress = elapsed / duration;

            float currentAngle = Mathf.Lerp(0.9f, 0.3f, progress);

            sr.GetPropertyBlock(_mpb);
            _mpb.SetFloat(ArcAngleID, currentAngle);
            sr.SetPropertyBlock(_mpb);

            yield return null;
        }

        Destroy(gameObject);
    }
}
