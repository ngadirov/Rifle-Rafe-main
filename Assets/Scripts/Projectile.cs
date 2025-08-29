using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{

    Rigidbody2D rigidbody2d;
    public Vector2 direction;
    public float speed;
    public float rotation;
    public string sender;

	void Start()
    {
        transform.rotation = Quaternion.Euler(0, 0, rotation);
    }

    // Update is called once per frame
    void Update()
    {
        //if (transform.position.magnitude > 50.0f)
        //{
        //    Destroy(gameObject);
        //}
        transform.Translate(direction * speed * Time.deltaTime);
    }


    private void OnTriggerEnter2D(Collider2D collision) {
        Destroy(gameObject);
    }

}
