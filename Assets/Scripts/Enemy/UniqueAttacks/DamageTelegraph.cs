using System.Collections;
using UnityEngine;

public class DamageTelegraph : MonoBehaviour
{
    [SerializeField] private Transform fillTransform;
    [SerializeField] private LayerMask playerLayer;

    public void InitAndStart(float duration, float damage, Vector2 areaSize)
    {
        if (transform.parent != null)
        {
            Vector2 parentScale = transform.parent.lossyScale;

            transform.localScale = new Vector2(areaSize.x / parentScale.x, areaSize.y / parentScale.y);
        }
        else
        {
            transform.localScale = new Vector2(areaSize.x, areaSize.y);
        }

            StartCoroutine(FillAndDamageRoutine(duration, damage));
    }

    private IEnumerator FillAndDamageRoutine(float duration, float damage)
    {
        float timer = 0f;

        Vector2 initialScale = new Vector2(1f, 0f);
        fillTransform.localScale = initialScale;

        while (timer < duration)
        {
            timer += Time.deltaTime;
            float progress = timer / duration;

            fillTransform.localScale = new Vector2(1f, progress);

            yield return null;
        }

        CheckDamage(damage);
        Destroy(gameObject);
    }

    private void CheckDamage(float damage)
    {
        Vector2 boxCenter = (Vector2)transform.position + (Vector2)transform.up * (transform.lossyScale.y / 2f);

        Collider2D hitPlayer = Physics2D.OverlapBox(boxCenter, transform.lossyScale, transform.eulerAngles.z, playerLayer);

        if (hitPlayer != null)
        {
            Player plr = hitPlayer.GetComponent<Player>();
            if (plr != null)
            {
                plr.TakeDamage(damage);
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Vector2 boxCenter = (Vector2)transform.position + (Vector2)transform.up * (transform.lossyScale.y / 2f);

        Matrix4x4 rotationMatrix = Matrix4x4.TRS(boxCenter, transform.rotation, Vector2.one);
        Gizmos.matrix = rotationMatrix;
        Gizmos.DrawWireCube(Vector2.zero, transform.lossyScale);
    }
}
