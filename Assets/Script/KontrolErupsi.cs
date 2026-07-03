using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewBehaviourScript : MonoBehaviour
{
    public ParticleSystem asap;
    public ParticleSystem lava;

    public AudioSource suaraLedakan;

    public GoyangKamera efekGempa;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            ErupsiMulai();
        }
    }

    void ErupsiMulai()
    {
        if (!asap.isPlaying)
        {
            asap.Play();
            lava.Play();
            suaraLedakan.Play();
            if (efekGempa != null)
            {
                efekGempa.PemicuGempa();
            }
            Debug.Log("Gunung Meletus!");
        }
    }
}
