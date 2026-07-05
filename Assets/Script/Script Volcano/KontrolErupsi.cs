using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;

public class KontrolErupsi : MonoBehaviour
{
    public ParticleSystem asap;
    public ParticleSystem lava;

    public AudioSource suaraLedakan;

    public VolcanoSpawner volcanoSpawner;

    private CinemachineImpulseSource impulseSource;

    public float waktuTunggu = 30f;

    void Start()
    {
        impulseSource = GetComponent<CinemachineImpulseSource>();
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

            if (impulseSource != null)
            {
                impulseSource.GenerateImpulse();
            }

            if (volcanoSpawner != null)
            {
                volcanoSpawner.MulaiSemburanBatu();
            }
        }
    }
}
