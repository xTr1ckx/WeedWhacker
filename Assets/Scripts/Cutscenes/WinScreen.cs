using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class WinScreen : MonoBehaviour
{
    //public GameObject winUI;
    public EnemyCounter enemyCounter;
    
    void Update()
    {
        if(enemyCounter.GetEnemyCount() == 0)
        {
            //winUI.SetActive(true);
            SceneManager.LoadScene("EndCutscene",LoadSceneMode.Single);
        }
    }
}
