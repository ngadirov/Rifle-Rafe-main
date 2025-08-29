using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeathAnim : MonoBehaviour
{

    public bool finish = false;



    // Update is called once per frame
    void Update()
    {
        if (finish) Destroy(gameObject) ;
    }
}
