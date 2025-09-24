using UnityEngine;

public class PlatformMovement : MonoBehaviour
{
    // You can set these values in the Inspector
    public float speed = 3f;
    public float moveDistance = 5f;

    private Vector3 startPosition;
    private int direction = 1; // 1 for right, -1 for left

    void Start()
    {
        // Remember the object's starting position
        startPosition = transform.position;
    }

    void Update()
    {
        // 1. Move the object
        // The object moves in the current direction (either right or left)
        transform.Translate(Vector3.right * direction * speed * Time.deltaTime);

        // 2. Check boundaries and reverse direction
        // If the object has moved past its right boundary...
        if (transform.position.x >= startPosition.x + moveDistance)
        {
            // ...tell it to move left
            direction = -1;
        }
        // Or if the object has moved past its left boundary...
        else if (transform.position.x <= startPosition.x - moveDistance)
        {
            // ...tell it to move right
            direction = 1;
        }
    }
}