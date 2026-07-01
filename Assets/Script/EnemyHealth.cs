using UnityEngine;
using System.Collections;

public class EnemyHealth : MonoBehaviour
{
    public int health = 1;
    private SpriteRenderer sr;
    private Color originalColor;
    public int scoreValue = 40;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        originalColor = sr.color;
    }

    public void TakeDamage(int damage)
    {
        

        health -= damage;

        

        StartCoroutine(FlashRed());

        if (health <= 0)
        {
            ScoreManager.Instance.AddScore(scoreValue);

            Destroy(gameObject);
        }
    }

    public void Knockback(Vector2 direction, float force)
    {
        transform.position += (Vector3)(direction * force);
    }

    IEnumerator FlashRed()
    {
        sr.color = Color.red;

        yield return new WaitForSeconds(0.1f);

        sr.color = originalColor;
    }
}