using UnityEngine;

public class Boss : MonoBehaviour
{
    public enum BossState
    {
        Enter,
        Attack,
        Dead
    }

    public BossState currentState;

    public float speed = 2f;

    public int hp = 30;

    public GameObject bulletPrefab;

    float shootTimer;

    int moveDirection = 1;

    void Start()
    {
        currentState = BossState.Enter;
    }

    void Update()
    {
        switch(currentState)
        {
            case BossState.Enter:
                EnterState();
                break;

            case BossState.Attack:
                AttackState();
                break;

            case BossState.Dead:
                DeadState();
                break;
        }
    }

    void EnterState()
    {
        transform.position += Vector3.down * speed * Time.deltaTime;

        if(transform.position.y <= 3)
        {
            currentState = BossState.Attack;
        }
    }

    void AttackState()
    {
        transform.position += Vector3.right * moveDirection * speed * Time.deltaTime;

        if(transform.position.x > 7)
        {
            moveDirection = -1;
        }

        if(transform.position.x < -7)
        {
            moveDirection = 1;
        }

        shootTimer += Time.deltaTime;

        if(shootTimer > 0.5f)
        {
            shootTimer = 0;

            Instantiate(bulletPrefab, transform.position, Quaternion.identity);
        }
    }

    void DeadState()
    {
        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Bullet"))
        {
            hp--;

            Destroy(other.gameObject);

            if(hp <= 0)
            {
                currentState = BossState.Dead;

                GameManager.instance.AddScore(100);

                GameManager.instance.killCount = 0;

                GameManager.instance.bossSpawned = false;
            }
        }
    }
}