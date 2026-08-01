using System.Collections;
using UnityEngine;

public class ScaleIndicator : MonoBehaviour
{
    // Ukuran target akhir dari indikator ini
    public Vector3 targetScale = new Vector3(3f, 0.1f, 3f); // Sesuaikan x dan z dengan luas area jatuh
    
    // Referensi ke script Spawner untuk tahu berapa lama delay-nya
    private float animationDuration; 

    public void MulaiAnimasi(float duration)
    {
        animationDuration = duration;
        // Mulai coroutine untuk mengubah ukuran
        StartCoroutine(AnimateScaleRoutine());
    }

    private IEnumerator AnimateScaleRoutine()
    {
        float elapsedTime = 0f;
        Vector3 initialScale = new Vector3(0.1f, 0.1f, 0.1f); // Mulai dari hampir tidak terlihat
        transform.localScale = initialScale;

        while (elapsedTime < animationDuration)
        {
            elapsedTime += Time.deltaTime;
            
            // Hitung persentase waktu yang berjalan (0.0f sampai 1.0f)
            float percentage = elapsedTime / animationDuration;

            // Gunakan Lerp (Linear Interpolation) untuk mengubah skala secara halus
            transform.localScale = Vector3.Lerp(initialScale, targetScale, percentage);

            yield return null; // Tunggu frame berikutnya
        }

        // Pastikan skala akhir tepat
        transform.localScale = targetScale;
    }
}