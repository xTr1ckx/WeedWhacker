using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Controls : MonoBehaviour
{
    void OnEnable()
    {
        SceneManager.LoadScene("ControlScene",LoadSceneMode.Single);
    }
}
