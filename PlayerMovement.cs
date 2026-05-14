using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;

    void Update()
    {
        float moveX = Input.GetAxis("Horizontal");
        float moveY = Input.GetAxis("Vertical");

        Vector3 movement = new Vector3(moveX, moveY, 0);

        transform.position += movement * speed * Time.deltaTime;

        float clampX = Mathf.Clamp(transform.position.x, -10f, 10f);
        float clampY = Mathf.Clamp(transform.position.y, -4.5f, 4.5f);

        transform.position = new Vector3(clampX, clampY, 0);
    }
}