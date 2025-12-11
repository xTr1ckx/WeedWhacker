using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpitterAudio : MonoBehaviour
{
    public AudioSource hurt;
    public AudioSource spit;

    void HurtSound()
    {
        hurt.Play();
    }

    void SpitSound()
    {
        spit.Play();
    }
}
