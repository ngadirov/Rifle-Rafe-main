using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Paramaters : MonoBehaviour {
    
    //World Borders
    public static float horizontalBorder = 3.0f;
    public static float verticalBorder = 5.0f;
    
    Vector3 size;

    public static int player1Damage = 10;
    public static int player2Damage = 10;
    public static int enemyDamage = 12;

    public static float fireRate = 0.1f;

    public static float moveSpeed = 5f;

    private void OnDrawGizmosSelected() {
        Gizmos.color = Color.blue;
        size = new Vector3(2*horizontalBorder, 2*verticalBorder, 0);
        Gizmos.DrawWireCube(Vector3.zero, size);
    }
}