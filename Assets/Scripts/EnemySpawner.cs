using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public int roundEnemies;
    public int enemiesLeft;
    [SerializeField]
    GameObject[] enemyPool;

    [SerializeField]GameObject enemigoCapitan;
    [SerializeField]GameObject enemigoBoss;

    [SerializeField]
    float timer, timerModifier_step;
    float timerModifier;
    float spawnTimer;
    int i, round;

    void Start()
    {
        enemiesLeft = roundEnemies;
        timerModifier = 0f;
        spawnTimer = timer;
        i = 0;
        round = 1;
    }

    // Update is called once per frame
    void Update()
    {
        Debug.Log("Ronda: " + round + ", i: " + i + ", enemigos-Ronda: " + roundEnemies + ", enemigos-Restante: " + enemiesLeft);
        spawnTimer -= Time.deltaTime;
        if(spawnTimer < 0 && i < roundEnemies) {
            i++;
            spawnTimer = timer - timerModifier;
            GameObject enemy = Instantiate(enemyPool[Random.Range(0, enemyPool.Length)]);
            enemy.transform.SetParent(transform);
            Health h = enemy.GetComponent<Health>();
            h.enemySpawnerParent = this;
        }
        if(enemiesLeft == 0) {
            round++;
            if(round%3==0){
                if(round == 21){
                    enemiesLeft = -1;
                    GameObject boss = Instantiate(enemigoBoss);
                    Health h = boss.GetComponent<Health>();
                    h.enemySpawnerParent = this;
                }else {
                    timerModifier += timerModifier_step;
                    GameObject capitan = Instantiate(enemigoCapitan);
                    Health h = capitan.GetComponent<Health>();
                    h.enemySpawnerParent = this;
                    enemiesLeft = 1;
                    i = 1;
                }
                roundEnemies = 1;
            }else {
                roundEnemies = 5 + (int)(Mathf.Round(round * 1.5f));
                i = 0;
                
                enemiesLeft = roundEnemies;
            }
        }
    }
}
