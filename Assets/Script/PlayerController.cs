using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;

    private Rigidbody2D rb;
    private Vector2 movement;
    private Animator animator;
    private SpriteRenderer sr;
    public Transform Bat;
    public SpriteRenderer shieldSR;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");

        bool isRunning = movement.magnitude > 0;

        animator.SetBool("isRunning", isRunning);

        if (movement.x > 0)
        {
            sr.flipX = false;
        }
        else if (movement.x < 0)
        {
            sr.flipX = true;
        }

        if (movement.x > 0)
        {
            sr.flipX = false;
            Bat.localPosition = new Vector2(0f, 0f);
        }
        else if (movement.x < 0)
        {
            sr.flipX = true;
            Bat.localPosition = new Vector2(-0.0001f, 0f);
        }

        SpriteRenderer batSR = Bat.GetComponent<SpriteRenderer>();

        if (movement.x > 0)
        {
            batSR.flipX = false;
        }
        else if (movement.x < 0)
        {
            batSR.flipX = true;
        }

        if (movement.x > 0)
        {
            sr.flipX = false;

            if (shieldSR != null)
                shieldSR.flipX = false;
        }
        else if (movement.x < 0)
        {
            sr.flipX = true;

            if (shieldSR != null)
                shieldSR.flipX = true;
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = movement.normalized * moveSpeed;
    }
}
