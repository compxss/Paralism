using UnityEngine;

public class CentipedeSegment : MonoBehaviour
{
    [SerializeField] private GameObject segment;

    public GameObject frontSegment;
    public GameObject backSegment;

    [SerializeField] private bool isHead; 

    [SerializeField] private float spacing;

    private Transform playerPos;

    private EnemyStats es;

    void Start()
    {
        es = GetComponent<EnemyStats>();
        playerPos = PlayerStats.instance.gameObject.transform;

        if (isHead && backSegment == null)
        {
            InitTail();
        }
    }

    void Update()
    {
        if (frontSegment != null)
        {
            Vector3 targetPos = frontSegment.transform.position;
            float distance = Vector3.Distance(transform.position, targetPos);

            if (distance > spacing)
            {
                transform.position = Vector3.MoveTowards(transform.position, targetPos, es.control.speed * Time.deltaTime);

                Vector3 lookDir = targetPos - transform.position;
                if (lookDir != Vector3.zero)
                {
                    float angle = Mathf.Atan2(lookDir.x, lookDir.y) * Mathf.Deg2Rad;
                    Vector3 difference = PlayerStats.instance.transform.position - transform.position;
                    float rotZ = Mathf.Atan2(difference.y, difference.x) * Mathf.Rad2Deg;
                    transform.rotation = Quaternion.Euler(0f, 0f, rotZ + es.control.offset);
                }
            }
        }
        else
        {
            transform.position = Vector3.MoveTowards(transform.position, playerPos.position, es.control.speed * Time.deltaTime);

            Vector3 moveDirection = playerPos.position - transform.position;
            if (moveDirection != Vector3.zero)
            {
                float angle = Mathf.Atan2(moveDirection.x, moveDirection.y) * Mathf.Deg2Rad;
                Vector3 difference = PlayerStats.instance.transform.position - transform.position;
                float rotZ = Mathf.Atan2(difference.y, difference.x) * Mathf.Rad2Deg;
                Quaternion targetRotate = Quaternion.Euler(0f, 0f, rotZ + es.control.offset);

                transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotate, es.control.rotateSpeed * Time.deltaTime);
            }
        }
    }

    private void InitTail()
    {
        GameObject currentFront = gameObject;
        int randomIndex;

        randomIndex = Random.Range(5, 15);
        for (int i = 0; i < randomIndex; i++)
        {
            Vector3 spawnPos = currentFront.transform.position - currentFront.transform.up * spacing;
            GameObject newSegment = Instantiate(segment, spawnPos, currentFront.transform.rotation);

            CentipedeSegment segmentS = newSegment.GetComponent<CentipedeSegment>();

            segmentS.isHead = false;

            segmentS.frontSegment = currentFront;

            if (currentFront == gameObject)
            {
                backSegment = newSegment;
            }
            else
            {
                currentFront.GetComponent<CentipedeSegment>().backSegment = newSegment;
            }

            currentFront = newSegment;
        }
    }

    public void Die()
    {
        if (frontSegment == null && backSegment != null)
        {
            if (backSegment.TryGetComponent<BossAttackSystem>(out var cas))
            {
                cas.enabled = true;
            }
        }

        Destroy(gameObject);
    }
}
