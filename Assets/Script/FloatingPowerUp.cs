using UnityEngine;

public class FloatingPowerUp : MonoBehaviour
{
    public float floatHeight = 0.2f;
    public float floatSpeed = 2f;

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        float yOffset =
            Mathf.Sin(Time.time * floatSpeed) * floatHeight;

        transform.position =
            startPos + new Vector3(0f, yOffset, 0f);
    }
}