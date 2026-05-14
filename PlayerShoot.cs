using UnityEngine;

public class PlayerShoot : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform shootPoint;

    public float fireRate = 0.2f;

    float nextFire;

    void Update()
    {
        if(Time.time > nextFire)
        {
            nextFire = Time.time + fireRate;

            Instantiate(bulletPrefab, shootPoint.position, Quaternion.identity);
        }
    }
}