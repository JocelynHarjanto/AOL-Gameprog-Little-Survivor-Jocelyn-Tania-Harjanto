using UnityEngine;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    public int health = 3;

    private SpriteRenderer sr;
    private Color originalColor;

    private UImanager uiManager;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        originalColor = sr.color;

        uiManager = FindFirstObjectByType<UImanager>();
        uiManager.UpdateHearts(health);
    }

    public void TakeDamage(int damage)
    {
        health -= damage;

        uiManager.UpdateHearts(health);

        StartCoroutine(FlashRed());

        if (health <= 0)
        {
            GetComponent<PlayerController>().enabled = false;

            uiManager.GameOver();
        }
    }

    IEnumerator FlashRed()
    {
        sr.color = Color.red;

        yield return new WaitForSeconds(0.1f);

        sr.color = originalColor;
    }
}