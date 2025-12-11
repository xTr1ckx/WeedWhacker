using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyRootAudio : MonoBehaviour
{
    public AudioSource hurt;
    public AudioSource slap;

    void HurtSound()
    {
        hurt.Play();
    }

    void SlapSound()
    {
        slap.Play();
    }
}

