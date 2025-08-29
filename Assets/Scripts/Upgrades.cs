using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Upgrades : MonoBehaviour
{


    [SerializeField] float speed, rotation, timer;
    [SerializeField] GameObject bulletPrefab;
    public int lvUpgrade;
    [SerializeField] float timerBuff;
    float bulletRate = Paramaters.fireRate;
    float cooldown;
    [SerializeField] bool isPlayer;

    // Start is called before the first frame update
    void Start()
    {
        timerBuff = timer;
        cooldown = 0;
        lvUpgrade = 0;
    }

    // Update is called once per frame
    void Update()
    {
        cooldown -= Time.deltaTime;
        if (lvUpgrade > 0)
        {
            if(cooldown <= 0)
			{
                if(timerBuff > 0)
                { 
                    if (lvUpgrade >= 1)
                    {
                        Vector3 d1 = new Vector3(0, 1, 0);
                        d1 = Quaternion.Euler(0, 0, 60) * d1;
                        GameObject bullet1 = Instantiate(bulletPrefab, transform.position + Vector3.up * 0.5f, Quaternion.identity);
                        Projectile b1 = bullet1.GetComponent<Projectile>();
                        b1.direction = d1;
                        b1.speed = speed;
                        b1.sender = gameObject.name;

                        Vector3 d2 = new Vector3(0, 1, 0);
                        d2 = Quaternion.Euler(0, 0, -60) * d2;
                        GameObject bullet2 = Instantiate(bulletPrefab, transform.position + Vector3.up * 0.5f, Quaternion.identity);
                        Projectile b2 = bullet2.GetComponent<Projectile>();
                        b2.direction = d2;
                        b2.speed = speed;
                        b2.sender = gameObject.name;
                        cooldown = bulletRate;
                        StartCoroutine(DestroyOverSeconds(3.0f, bullet1));
                        StartCoroutine(DestroyOverSeconds(3.0f, bullet2));
                    } 

                    if (lvUpgrade >= 2)
                    {
                        Vector3 u2d1 = new Vector3(0, 1, 0);
                        u2d1 = Quaternion.Euler(0, 0, 30) * u2d1;
                        GameObject u2bullet1 = Instantiate(bulletPrefab, transform.position + Vector3.up * 0.5f, Quaternion.identity);
                        Projectile u2b1 = u2bullet1.GetComponent<Projectile>();
                        u2b1.direction = u2d1;
                        u2b1.speed = speed;
                        u2b1.sender = gameObject.name;

                        Vector3 u2d2 = new Vector3(0, 1, 0);
                        u2d2 = Quaternion.Euler(0, 0, -30) * u2d2;
                        GameObject u2bullet2 = Instantiate(bulletPrefab, transform.position + Vector3.up * 0.5f, Quaternion.identity);
                        Projectile u2b2 = u2bullet2.GetComponent<Projectile>();
                        u2b2.direction = u2d2;
                        u2b2.speed = speed;
                        u2b2.sender = gameObject.name;
                        cooldown = bulletRate;
                        StartCoroutine(DestroyOverSeconds(3.0f, u2bullet1));
                        StartCoroutine(DestroyOverSeconds(3.0f, u2bullet2));
                    }
                    if (lvUpgrade >= 3)
                    {
                        Vector3 u3d1 = new Vector3(0, 1, 0);
                        //u3d1 = Quaternion.Euler(0, 0, 0) * u3d1;
                        GameObject u3bullet1 = Instantiate(bulletPrefab, transform.position + Vector3.up * 0.5f + Vector3.left * 0.2f, Quaternion.identity);
                        Projectile u3b1 = u3bullet1.GetComponent<Projectile>();
                        u3b1.direction = u3d1;
                        u3b1.speed = speed;
                        u3b1.sender = gameObject.name;

                        Vector3 u3d2 = new Vector3(0, 1, 0);
                        //u3d2 = Quaternion.Euler(0, 0, 0) * u3d2;
                        GameObject u3bullet2 = Instantiate(bulletPrefab, transform.position + Vector3.up * 0.5f + Vector3.right * 0.2f , Quaternion.identity);
                        Projectile u3b2 = u3bullet2.GetComponent<Projectile>();
                        u3b2.direction = u3d2;
                        u3b2.speed = speed;
                        u3b2.sender = gameObject.name;
                        cooldown = bulletRate;
                        StartCoroutine(DestroyOverSeconds(3.0f, u3bullet1));
                        StartCoroutine(DestroyOverSeconds(3.0f, u3bullet2));
                    }
                    cooldown = bulletRate;
                } 
                else
				{
                    if(lvUpgrade >= 1)
					{
                        lvUpgrade--;
                        timerBuff = timer;
					}
				}
            }
            timerBuff -= Time.deltaTime;
        }
    }
    public IEnumerator DestroyOverSeconds(float time, GameObject obj)
    {
        yield return new WaitForSeconds(time);
        Destroy(obj);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == 18)
        {
            lvUpgrade++;
            timerBuff = timer;
        }
        if (!isPlayer && collision.gameObject.layer == 14) Destroy(gameObject);
    }

}
    


