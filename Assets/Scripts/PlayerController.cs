using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour {

    //movement variables
    float moveSpeed;
    float horizontal;
    float vertical;
    Vector2 direction;


    Rigidbody2D body;

    float horizontalBorder;
    float verticalBorder;
    Vector2 screenPos;

    [SerializeField]
    private GameObject sc;

    public GameObject projectilePrefab;

    float fireRate;
    float coolDown;
    string sender;


    [SerializeField] Health health;

    int enemyDamage;

    [SerializeField] Animator animator;
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip audioClip;

    [SerializeField] bool dead;

    private float timer1;
    private float timer2;
    [SerializeField] private float timer1Max;
    [SerializeField] private float timer2Max;


    private void Awake() {
        horizontalBorder = Paramaters.horizontalBorder;
        verticalBorder = Paramaters.verticalBorder;
    }



    // Start is called before the first frame update
    void Start() {
        body = GetComponent<Rigidbody2D>();

        fireRate = Paramaters.fireRate;
        moveSpeed = Paramaters.moveSpeed;
        enemyDamage = Paramaters.enemyDamage;
        dead = false;
    }

    private void OnEnable() {

        timer1 = timer1Max;
        timer2Max = timer1Max / 111f;
        timer2 = timer2Max;
    }

    // Update is called once per frame
    void FixedUpdate() {

        if (transform.position.x < sc.transform.position.x - horizontalBorder) { transform.position = new Vector3(sc.transform.position.x - horizontalBorder, transform.position.y, transform.position.z); }
        if (transform.position.x > sc.transform.position.x + horizontalBorder) { transform.position = new Vector3(sc.transform.position.x + horizontalBorder, transform.position.y, transform.position.z); }
        if (transform.position.y < sc.transform.position.y - verticalBorder) { transform.position = new Vector3(transform.position.x, sc.transform.position.y - verticalBorder, transform.position.z); }
        if (transform.position.y > sc.transform.position.y + verticalBorder) { transform.position = new Vector3(transform.position.x, sc.transform.position.y + verticalBorder, transform.position.z); }

        if (gameObject.name == "Nave 1") {
            horizontal = Input.GetAxisRaw("Horizontal_PlayerLeft");
            vertical = Input.GetAxisRaw("Vertical_PlayerLeft");
            Vector2 direction = new Vector2(horizontal, vertical).normalized;
            body.velocity = direction * moveSpeed;

            if (!dead) {
                if (Input.GetKey(KeyCode.H)) {
                    sender = "Nave 1";
                    Shoot();
                }
                if (coolDown > 0) {
                    coolDown -= Time.deltaTime;
                }

            }
        }

        if (gameObject.name == "Nave 2") {
            //Debug.Log(sc.transform.position);
            horizontal = Input.GetAxisRaw("Horizontal_PlayerRight");
            vertical = Input.GetAxisRaw("Vertical_PlayerRight");
            Vector2 direction = new Vector2(horizontal, vertical).normalized;
            body.velocity = direction * moveSpeed;
            if (!dead) {
                if (Input.GetKey(KeyCode.L)) {
                    sender = "Nave 2";
                    Shoot();
                    Debug.Log(gameObject.name);
                }
                if (coolDown > 0) {
                    coolDown -= Time.deltaTime;
                }

            }

        }

        if (dead) timer1 = timer1Max;

    }

        void Shoot() {
            if (coolDown > 0) return;

            coolDown = fireRate;

            GameObject projectileObject = Instantiate(projectilePrefab, body.position + Vector2.up * 0.5f, Quaternion.identity);
            audioSource.PlayOneShot(audioClip);
            StartCoroutine(DestroyOverSeconds(3.0f, projectileObject));
            Projectile projectile = projectileObject.GetComponent<Projectile>();
            projectile.direction = new Vector2(0, 1);
            projectile.sender = sender;
        }

        public IEnumerator DestroyOverSeconds(float time, GameObject obj) {
            yield return new WaitForSeconds(time);
            Destroy(obj);
        }


        private void OnTriggerEnter2D(Collider2D collision) {

            if (!dead) {
                if (collision.gameObject.layer == 12) health.ChangeHealth(-enemyDamage);
                if (collision.gameObject.layer == 18) health.ChangeHealth(10);
            }
        }


        private void Update() {

            if (dead) {
                timer1 -= Time.deltaTime;
                if (timer1 >= 0) {
                    timer2 -= Time.deltaTime;
                    if (timer2 <= 0) {
                        health.ChangeHealth(1);
                        timer2 = timer2Max;
                    }
                }
            }
        }
    }


    


