using UnityEngine;

public class PowerUp : MonoBehaviour
{
    public enum PowerUpType
    {
        Speed,
        DoubleScore,
        Shield
    }

    public PowerUpType powerType;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerPowerUps player =
                other.GetComponent<PlayerPowerUps>();

            player.ApplyPowerUp(powerType);

            Destroy(gameObject);
        }
    }
}
