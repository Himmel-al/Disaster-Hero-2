using System.Collections;
using UnityEngine;

public class BatuSpawner : MonoBehaviour
{
    [Header("Prefab References")]
    public GameObject warningIndicatorPrefab; // Prefab indikator merah
    public GameObject batuPrefab;              // Prefab batu

    [Header("Spawn Settings")]
    public Vector3 areaCenter;                 // Titik pusat area jatuhnya batu
    public Vector3 areaSize;                   // Ukuran luas area (X dan Z)
    public float spawnInterval = 3f;           // Jeda waktu antar batu (detik)
    public float delaySebelumJatuh = 2f;      // Waktu tunggu indikator sebelum batu jatuh
    public float ketinggianSpawn = 15f;        // Ketinggian batu muncul di udara

    private void Start()
    {
        // Jalankan pemunculan batu secara berulang
        StartCoroutine(RoutineSpawnBatu());
    }

    private IEnumerator RoutineSpawnBatu()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnInterval);

            // 1. Hitung posisi acak di dalam area
            Vector3 randomPos = new Vector3(
                Random.Range(areaCenter.x - areaSize.x / 2, areaCenter.x + areaSize.x / 2),
                areaCenter.y,
                Random.Range(areaCenter.z - areaSize.z / 2, areaCenter.z + areaSize.z / 2)
            );

            // 2. Jalankan Coroutine untuk proses indikator & batu jatuh
            StartCoroutine(ProsesJatuhBatu(randomPos));
        }
    }

    private IEnumerator ProsesJatuhBatu(Vector3 targetPosition)
    {
        // A. Spawn Indikator Merah di tanah
        GameObject indicator = Instantiate(warningIndicatorPrefab, targetPosition, Quaternion.identity);

        // --- TAMBAHAN UNTUK ANIMASI ---
        // Coba ambil salah satu script animasi (pilih salah satu)
        ScaleIndicator scaleScript = indicator.GetComponent<ScaleIndicator>();

        // Beritahu script animasi untuk mulai beraksi selaman 'delaySebelumJatuh'
        if (scaleScript != null) scaleScript.MulaiAnimasi(delaySebelumJatuh);
        // ---------------------------------

        // B. Tunggu beberapa detik (pemain punya waktu untuk menghindar)
        yield return new WaitForSeconds(delaySebelumJatuh);

        // C. Hapus Indikator
        Destroy(indicator);

        // D. Spawn Batu di udara
        Vector3 spawnBatuPos = targetPosition + Vector3.up * ketinggianSpawn;
        GameObject batu = Instantiate(batuPrefab, spawnBatuPos, Quaternion.identity);

        // E. Hapus batu otomatis
        Destroy(batu, 5f);
    }

    // Menampilkan visual kotak area di Scene View (Editor)
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(areaCenter, areaSize);
    }

    
}