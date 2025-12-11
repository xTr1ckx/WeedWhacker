using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EnemyCounter : MonoBehaviour
{
    GameObject[] enemies;
    public Text enemyCount;

    void Update()
    {
        enemies = GameObject.FindGameObjectsWithTag("Enemy");

        enemyCount.text = enemies.Length.ToString();
    }

    public int GetEnemyCount()
    {
        return enemies.Length;
    }
}
