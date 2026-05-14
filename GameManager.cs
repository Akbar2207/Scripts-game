using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public int score = 0;
    public int killCount = 0;

    public bool bossSpawned = false;

    public int hp = 3;

    public GameObject bossPrefab;

    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI hpText;

    public GameObject gameOverText;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        UpdateHP();
    }

    public void AddScore(int amount)
    {
        score += amount;

        killCount++;

        scoreText.text = "Score : " + score;

        if(killCount >= 40 && bossSpawned == false)
        {
            bossSpawned = true;

            SpawnBoss();
        }
    }

    public void DamagePlayer(int damage)
    {
        if(hp <= 0)
        {
            return;
        }

        hp -= damage;

        if(hp < 0)
        {
            hp = 0;
        }

        UpdateHP();

        if(hp <= 0)
        {
            GameOver();
        }
    }

    void UpdateHP()
    {
        hpText.text = "HP : " + hp;
    }

    void SpawnBoss()
    {
        Vector3 spawnPos = new Vector3(0, 6, 0);

        Instantiate(
            bossPrefab,
            spawnPos,
            Quaternion.Euler(0, 0, -90)
        );
    }

    public void GameOver()
    {
        gameOverText.SetActive(true);

        Time.timeScale = 0;
    }
}