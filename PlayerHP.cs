using UnityEngine;
using TMPro;
using System.Collections;

public class PlayerHP : MonoBehaviour
{
    public int hp = 3;

    public TextMeshProUGUI hpText;

    private SpriteRenderer sr;

    private bool isHit = false;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();

        UpdateHP();
    }

    void UpdateHP()
    {
        hpText.text = "HP : " + hp;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("EnemyBullet") && !isHit)
        {
            hp--;

            if(hp < 0)
            {
                hp = 0;
            }

            UpdateHP();

            Destroy(other.gameObject);

            StartCoroutine(HitEffect());

            if(hp <= 0)
            {
                GameManager.instance.GameOver();

                Destroy(gameObject, 0.5f);
            }
        }
    }

    IEnumerator HitEffect()
    {
        isHit = true;

        for(int i = 0; i < 5; i++)
        {
            sr.enabled = false;

            yield return new WaitForSeconds(0.1f);

            sr.enabled = true;

            yield return new WaitForSeconds(0.1f);
        }

        isHit = false;
    }
}