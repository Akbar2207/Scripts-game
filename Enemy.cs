using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float speed = 2f;

    public GameObject bulletPrefab;

    float shootTimer;

    Transform player;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
        // gerak turun
        transform.position += Vector3.down * speed * Time.deltaTime;

        // mengikuti player
        if(player != null)
        {
            Vector3 target =
                new Vector3(
                    player.position.x,
                    transform.position.y,
                    0
                );

            transform.position = Vector3.MoveTowards(
                transform.position,
                target,
                2f * Time.deltaTime
            );
        }

        // nembak otomatis
        shootTimer += Time.deltaTime;

        if(shootTimer > 0.8f)
        {
            shootTimer = 0;

            Instantiate(
                bulletPrefab,
                transform.position,
                Quaternion.identity
            );
        }

        // hapus jika keluar layar
        if(transform.position.y < -6)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Player"))
        {
            GameManager.instance.DamagePlayer(1);

            Destroy(gameObject);
        }
    }
}