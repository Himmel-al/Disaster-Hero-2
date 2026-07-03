using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GoyangKamera : MonoBehaviour
{
    public float durasiGetar = 2.0f;
    public float kekuatanGetar = 0.2f;

    private Vector3 posisiAwalKamera;

    void OnEnable()
    {
        // Menyimpan posisi asli kamera sebelum digoyang
        posisiAwalKamera = transform.localPosition;
    }

    // Fungsi utama untuk memicu gempa yang bisa dipanggil dari script lain
    public void PemicuGempa()
    {
        StartCoroutine(MulaiGoyang());
    }

    private IEnumerator MulaiGoyang()
    {
        float waktuBerjalan = 0.0f;

        while (waktuBerjalan < durasiGetar)
        {
            // Menghitung posisi acak baru di sekitar posisi awal
            float x = Random.Range(-1f, 1f) * kekuatanGetar;
            float y = Random.Range(-1f, 1f) * kekuatanGetar;

            transform.localPosition = new Vector3(posisiAwalKamera.x + x, posisiAwalKamera.y + y, posisiAwalKamera.z);

            waktuBerjalan += Time.deltaTime;

            // Tunggu sampai frame berikutnya sebelum menggoyang lagi
            yield return null;
        }

        // Kembalikan kamera ke posisi semula setelah durasi habis
        transform.localPosition = posisiAwalKamera;
    }
}
