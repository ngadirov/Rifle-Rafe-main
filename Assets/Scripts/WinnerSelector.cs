using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class WinnerSelector : MonoBehaviour
{
    [SerializeField] GameObject winner1Canvas;
    [SerializeField] GameObject winner2Canvas;

    public void SelectWinner(string winner) {
        if (winner == "Nave1") winner1Canvas.SetActive(true);
        
        if (winner == "Nave2") winner2Canvas.SetActive(true);
    }
}
