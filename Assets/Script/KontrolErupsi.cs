using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewBehaviourScript : MonoBehaviour
{
    public ParticleSystem asap;
    public ParticleSystem lava;

    public AudioSource suaraLedakan;

    public float waktuTunggu = 10f;

    void Start()
    {
        // Jalankan Coroutine hitung mundur saat game dimulai
        StartCoroutine(HitungMundurErupsi());
    }

    IEnumerator HitungMundurErupsi()
    {
        // Perintah untuk menunggu selama X detik (sesuai nilai waktuTunggu)
        yield return new WaitForSeconds(waktuTunggu);

        // Setelah waktu habis, panggil fungsi erupsi
        ErupsiMulai();
    }

    void ErupsiMulai()
    {
        if (!asap.isPlaying)
        {
            asap.Play();
            lava.Play();
            suaraLedakan.Play();

        }
    }
}
