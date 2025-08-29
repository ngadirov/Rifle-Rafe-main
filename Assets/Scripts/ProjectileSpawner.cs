using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjectileSpawner : MonoBehaviour
{
    [SerializeField]
    private GameObject bulletPrefab;
    public float cooldownTimer, sprayTimer, minRotation, maxRotation, speed;
    public Vector3 direction;
    public int bullets, spray;
    float[] rotations;
    public bool isRandom, isSpiral, isSpray;
    public int spiralStep;

    float timer_shoot;
    float timer_spray;
    float lastRotation;
    int i;

    void Start()
    {
        i = 0;
        lastRotation = minRotation;
        timer_shoot = cooldownTimer;
        timer_spray = -1;
        rotations = new float[bullets];
        if(!isRandom) {
            DistributeRotations();
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(!isSpiral) {
                if(timer_shoot > 0) {
                    timer_shoot -= Time.deltaTime;
                    if(timer_shoot < 0) {
                        timer_shoot = cooldownTimer;
                        timer_spray = sprayTimer;
                        SpawnBullets();
                    }
                }
        }else {
            if(timer_spray > 0) {
                timer_spray -= Time.deltaTime;
            }
            if(timer_spray < 0) {
                if(timer_shoot > 0) {
                    timer_shoot -= Time.deltaTime;
                    if(timer_shoot < 0) {
                        timer_shoot = cooldownTimer;
                        SpawnBullets();
                        if(i >= spray) {
                            timer_spray = sprayTimer;
                            i = -1;
                        }
                        i++;
                    }
                }
            }
            
        }
    }

    public float[] DistributeRotations() {
        for(int i = 0; i < bullets; i++) {
            float fraction = (float)i/(float)bullets;
            float difference = maxRotation - minRotation;
            float fractionOfDifference = fraction * difference;
            rotations[i] = fractionOfDifference + minRotation;

        }
        return rotations;
    }

    public float[] RandomRotations() {
        for(int i = 0; i < bullets; i++) {
            rotations[i] = Random.Range(minRotation,maxRotation);
        }
        return rotations;
    }

    void SpawnBullets() {
        if(isRandom) {
            RandomRotations();
        }
        if(isSpiral) {
            GameObject bullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
            Projectile b = bullet.GetComponent<Projectile>();
            b.rotation = lastRotation;
            b.direction = direction;
            b.speed = speed;
            lastRotation += spiralStep;
            if(minRotation != maxRotation && (lastRotation >= maxRotation || lastRotation <= minRotation)) {
                spiralStep = -spiralStep;
            }
            StartCoroutine(DestroyOverSeconds(5.0f, bullet));
        }else{
            for(int i = 0; i < bullets; i++)
            {
                GameObject bullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
                Projectile b = bullet.GetComponent<Projectile>();
                b.rotation = rotations[i];
                b.direction = direction;
                b.speed = speed;
                StartCoroutine(DestroyOverSeconds(5.0f, bullet));
            }
        }
    }

    public IEnumerator DestroyOverSeconds(float time, GameObject obj) {
        yield return new WaitForSeconds(time);
        Destroy(obj);
    }
}
