using UnityEngine;
using System.Collections;

public class PlayerPowerUps : MonoBehaviour
{
    public PlayerController playerController;

    public bool shieldActive = false;
    public GameObject PlayerShield;

    private SpriteRenderer sr;
    private Color originalColor;

    public GameObject doubleScoreText;

    private Coroutine speedCoroutine;
    private Coroutine doubleScoreCoroutine;
    private Coroutine shieldCoroutine;

    private float originalSpeed;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        originalColor = sr.color;

        originalSpeed = playerController.moveSpeed;
    }

    public void ApplyPowerUp(PowerUp.PowerUpType type)
    {
        switch (type)
        {
            case PowerUp.PowerUpType.Speed:

                if (speedCoroutine != null)
                    StopCoroutine(speedCoroutine);

                speedCoroutine = StartCoroutine(SpeedBoost());
                break;

            case PowerUp.PowerUpType.DoubleScore:

                if (doubleScoreCoroutine != null)
                    StopCoroutine(doubleScoreCoroutine);

                doubleScoreCoroutine = StartCoroutine(DoubleScore());
                break;

            case PowerUp.PowerUpType.Shield:

                if (shieldCoroutine != null)
                    StopCoroutine(shieldCoroutine);

                shieldCoroutine = StartCoroutine(Shield());
                break;
        }
    }

    IEnumerator SpeedBoost()
    {
        playerController.moveSpeed = originalSpeed * 2f;

        sr.color = Color.yellow;

        yield return new WaitForSeconds(10f);

        playerController.moveSpeed = originalSpeed;

        sr.color = originalColor;

        speedCoroutine = null;
    }

    IEnumerator DoubleScore()
    {
        ScoreManager.Instance.scoreMultiplier = 2;

        doubleScoreText.SetActive(true);

        yield return new WaitForSeconds(10f);

        ScoreManager.Instance.scoreMultiplier = 1;

        doubleScoreText.SetActive(false);

        doubleScoreCoroutine = null;
    }

    IEnumerator Shield()
    {
        Debug.Log("Shield Activated!");

        shieldActive = true;

        PlayerShield.SetActive(true);

        yield return new WaitForSeconds(10f);

        shieldActive = false;

        PlayerShield.SetActive(false);

        shieldCoroutine = null;
    }
}
