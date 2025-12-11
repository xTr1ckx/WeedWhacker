using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Soundeffects : MonoBehaviour
{
    public AudioSource walk;
    public AudioSource punch;

    void WalkSound()
    {
        walk.Play();
    }

    void PunchSound()
    {
        punch.Play();
    }
}
