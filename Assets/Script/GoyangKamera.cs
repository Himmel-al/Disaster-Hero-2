using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GoyangKamera : MonoBehaviour
{
    public float durasiGetar = 2.0f;
    public float kekuatanGetar = 0.2f;

    private Vector3 offsetGetar = Vector3.zero;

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
            // Hitung pergeseran acak
            float x = Random.Range(-1f, 1f) * kekuatanGetar;
            float y = Random.Range(-1f, 1f) * kekuatanGetar;

            offsetGetar = new Vector3(x, y, 0);

            // Tambahkan nilai offset acak ini langsung ke posisi kamera saat itu juga
            // (Sehingga getaran terjadi secara relatif terhadap posisi pergerakan player)
            transform.localPosition += offsetGetar;

            waktuBerjalan += Time.deltaTime;

            yield return null;

            // Sebelum masuk ke frame berikutnya, kurangi kembali offset lama 
            // supaya kamera tidak makin lama makin bergeser menjauh dari player
            transform.localPosition -= offsetGetar;
        }

        // Pastikan posisi bersih kembali setelah gempa selesai
        offsetGetar = Vector3.zero;
    }
}
