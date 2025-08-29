using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Health : MonoBehaviour
{

    [SerializeField] int maxHealth;
    [SerializeField] int currentHealth;
    public EnemySpawner enemySpawnerParent;
    public HealthBar healthBar;
    public GameObject bufoArma;

    [SerializeField] bool isPlayer;
    bool isDead = false;

    [SerializeField] Animator animator;
    [SerializeField] bool isBoss;
    ProjectileSpawner pspawner;
    


    [SerializeField] bool dead;

    Vector3 lugarMuerte;

    [SerializeField] GameObject deathAnim;


    string winner = "none";
    string hitter;

    // Start is called before the first frame update
    void Start()
    {
        currentHealth = maxHealth;
        if (isPlayer)healthBar.SetMaxHealth(maxHealth);
		if (isBoss)
		{
            pspawner = GetComponent<ProjectileSpawner>();
        }
    }

    public void ChangeHealth(int amount) {
        if (currentHealth + amount > maxHealth) currentHealth = maxHealth;
        else if (currentHealth + amount <= 0) {
            if(!isDead && !isPlayer){
                isDead = true;
                currentHealth = 0;
                Death();
            }else if(isPlayer){
                currentHealth = 0;
                Death();
            }
        }
        else currentHealth = currentHealth + amount;
        if (isPlayer) healthBar.SetHealth(currentHealth);
    }

    void Death() {

        if (gameObject.tag == "FinalBoss") {
            if (winner == "none") {
                winner = hitter;
                GetComponent<WinnerSelector>().SelectWinner(winner);
            }
            
        }

        if(isPlayer) 
        {
            animator.SetTrigger("Death");
        }
        else{
            int r = Random.Range(0,50);
            if(r < 25 && bufoArma != null){
                Instantiate(bufoArma, transform.position, Quaternion.identity);
            }
            enemySpawnerParent.enemiesLeft -= 1;
            lugarMuerte = transform.position;
            Instantiate(deathAnim, lugarMuerte, Quaternion.identity);
            Debug.Log("Enemigo muerto, Quedan "+ enemySpawnerParent.enemiesLeft + "/" + enemySpawnerParent.roundEnemies);
            Destroy(gameObject);
        }
        
    }

	private void Update()
	{
		if (isBoss)
        { 
	        if(currentHealth <= maxHealth / 2)
	        {
                pspawner.cooldownTimer = 0.5f;

	        }
        }
    }

}
