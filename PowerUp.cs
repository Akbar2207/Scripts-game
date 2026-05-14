using UnityEngine;

public class PowerUp : MonoBehaviour
{
    public float speed = 2f;

    void Update()
    {
        transform.position += Vector3.down * speed * Time.deltaTime;

        if(transform.position.y < -6)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Player"))
        {
            PlayerShoot shoot = other.GetComponent<PlayerShoot>();

            shoot.fireRate = 0.05f;

            Destroy(gameObject);
        }
    }
}