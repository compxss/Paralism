using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private Vector2 moveInput;
    private Vector2 moveVelocity;

    public float moveInputMagnitude => moveInput.sqrMagnitude;

    public float offset;

    void Update()
    {
        Turns();
    }

    void FixedUpdate()
    {
        Move();
    }

    private void Move()
    {
        moveInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        moveVelocity = moveInput.normalized * ps.movementVariables.speed * ps.multiplierVariables.multiplierSP;
        rb.MovePosition(rb.position + moveVelocity * Time.fixedDeltaTime);
    }

    private void Turns()
    {
        if (!sm.pause && !sm.lostUIVariables.lost && !sm.boost)
        {
            Vector3 difference = Camera.main.ScreenToWorldPoint(Input.mousePosition) - transform.position;
            float rotZ = Mathf.Atan2(difference.y, difference.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, rotZ + offset);
        }
    }

    #region KOHCTAHT's
    private PlayerStats ps;
    private ScenesManager sm;

    private Rigidbody2D rb;

    void Start()
    {
        ps = PlayerStats.instance;
        sm = ScenesManager.instance;

        rb = GetComponent<Rigidbody2D>();
    }

    public static PlayerMovement instance;

    void Awake()
    {
        instance = this;
    }
    #endregion
}
