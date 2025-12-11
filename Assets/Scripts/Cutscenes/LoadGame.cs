using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadGame : MonoBehaviour
{
    private int nextScene;
    void Update()
    {
        if(Input.anyKey)
        {
            SceneManager.LoadScene("SampleScene",LoadSceneMode.Single);
        }
    }
}
