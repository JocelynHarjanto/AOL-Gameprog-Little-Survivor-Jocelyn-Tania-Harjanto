using UnityEngine;
using System.Collections;

public class PlayerAttack : MonoBehaviour
{
    public GameObject slashEffect;
    public float attackDuration = 0.2f;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            StartCoroutine(Attack());
        }
    }

    IEnumerator Attack()
    {
        slashEffect.SetActive(true);

        yield return new WaitForSeconds(attackDuration);

        slashEffect.SetActive(false);
    }
}