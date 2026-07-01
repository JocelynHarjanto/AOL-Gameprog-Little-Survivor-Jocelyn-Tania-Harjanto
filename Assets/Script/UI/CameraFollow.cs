using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;
    public BoxCollider2D cameraBounds;

    private float halfHeight;
    private float halfWidth;

    void Start()
    {
        halfHeight = Camera.main.orthographicSize;
        halfWidth = halfHeight * Camera.main.aspect;
    }

    void LateUpdate()
    {
        Bounds bounds = cameraBounds.bounds;

        float x = Mathf.Clamp(
            player.position.x,
            bounds.min.x + halfWidth,
            bounds.max.x - halfWidth
        );

        float y = Mathf.Clamp(
            player.position.y,
            bounds.min.y + halfHeight,
            bounds.max.y - halfHeight
        );

        transform.position = new Vector3(x, y, -10);
    }
}