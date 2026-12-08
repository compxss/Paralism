using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExplosionAnim : MonoBehaviour
{
    [SerializeField] private float duration;

    public Color explosionColor;

    private Material explosionMaterial;
    private float currentTime;

    void Start()
    {
        Renderer renderer = GetComponent<Renderer>();

        explosionMaterial = renderer.material;

        explosionMaterial.SetFloat("_Radius", 0);
        explosionMaterial.SetColor("_Color", explosionColor);
    }

    void Update()
    {
        if (currentTime < duration)
        {
            currentTime += Time.deltaTime;

            float progress = currentTime / duration;

            float currentRadius = Mathf.Lerp(0f, 0.45f, progress);
            explosionMaterial.SetFloat("_Radius", currentRadius);
        }
        else Destroy(gameObject);
    }

    void OnDestroy()
    {
        if (explosionMaterial != null)
        {
            Destroy(explosionMaterial);
        }
    }
}
