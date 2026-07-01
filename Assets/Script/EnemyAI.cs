using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    public float moveSpeed = 3f;

    private Transform player;
    private SpriteRenderer sr;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        Vector2 movementDirection =
            (player.position - transform.position).normalized;

        if (movementDirection.x > 0.1f)
        {
            sr.flipX = true;
        }
        else if (movementDirection.x < -0.1f)
        {
            sr.flipX = false;
        }

        transform.position = Vector2.MoveTowards(
            transform.position,
            player.position,
            moveSpeed * Time.deltaTime
        );
    }
}