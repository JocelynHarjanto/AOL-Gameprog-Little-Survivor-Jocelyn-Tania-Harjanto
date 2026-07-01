using UnityEngine;

public class BatHitbox : MonoBehaviour
{
    public int damage = 1;
    public float knockbackForce = 1.5f;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        EnemyHealth enemy =
            collision.GetComponent<EnemyHealth>();

        if (enemy != null)
        {
            enemy.TakeDamage(damage);

            Vector2 dir =
                (collision.transform.position -
                 transform.position).normalized;

            enemy.Knockback(dir, knockbackForce);
        }
    }
}
