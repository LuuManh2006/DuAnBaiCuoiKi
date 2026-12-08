using UnityEngine;

public class moveNPC : MonoBehaviour
{
    public float leftX = -5f;
    public float rightX = 5f;
    public float moveSpeed = 2f;

    private bool movingRight = true;

    void Update()
    {
        float direction = movingRight ? 1f : -1f;

        transform.position += Vector3.right * direction * moveSpeed * Time.deltaTime;

        if (movingRight && transform.position.x >= rightX)
        {
            movingRight = false;
            transform.rotation = Quaternion.Euler(0f, -180f, 0f);
        }
        else if (!movingRight && transform.position.x <= leftX)
        {
            movingRight = true;
            transform.rotation = Quaternion.Euler(0f, 0f, 0f);
        }
    }
}