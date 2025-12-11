using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyBatAudio : MonoBehaviour
{
    public AudioSource hurt;
    public AudioSource bite;

    void HurtSound()
    {
        hurt.Play();
    }

    void BiteSound()
    {
        bite.Play();
    }
}
