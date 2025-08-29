using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemigoController : MonoBehaviour
{

    public GameObject projectilePrefab;
    Vector3 direction = new Vector3(1, 0, 0);
    float timerDirection;
    [SerializeField]
    float speed,timer;
    [SerializeField]
    bool isSine;

    Health health;

    int player1Damage;
    int player2Damage;

    string winner;

    // Start is called before the first frame update
    void Start()
    {
        timerDirection = timer;
        health = GetComponent<Health>();
        player1Damage = Paramaters.player1Damage;
        player2Damage = Paramaters.player2Damage;
    }

    // Update is called once per frame
    void Update()
    {
        timerDirection -= Time.deltaTime;
        if(timerDirection < 0) {
            direction = -direction;
            timerDirection = timer;
        }
        transform.Translate(direction * speed * Time.deltaTime);
        if(isSine) {
            transform.position += transform.up * Mathf.Sin(5f*Time.time)*0.005f;

        }

    
    }

    private void OnTriggerEnter2D(Collider2D collision) {
        if (collision.gameObject.layer == 13) { 
            
            
            if (collision.gameObject.GetComponent<Projectile>().sender == "Nave 1") {
                health.ChangeHealth(-player1Damage);
            }
            if (collision.gameObject.GetComponent<Projectile>().sender == "Nave 2") {
                health.ChangeHealth(-player2Damage);
            }
        }
    }


}
