using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VolcanoSpawner : MonoBehaviour
{
    public GameObject rockPrefab; // Tarik prefab batu ke sini di Inspector
    public float spawnInterval = 1f; // Jeda waktu antar batu
    public float launchForceMin = 30f;
    public float launchForceMax = 50f;
    public float spreadAngle = 30f; // Tingkat penyebaran arah batu

    private void Start()
    {
        
    }

    public void MulaiSemburanBatu()
    {
        // Menjalankan fungsi SpawnRock secara berulang
        InvokeRepeating(nameof(SpawnRock), 0f, spawnInterval);
    }

    void SpawnRock()
    {
        // 1. Munculkan batu di posisi kawah
        GameObject newRock = Instantiate(rockPrefab, transform.position, Quaternion.identity);

        // 2. Ambil komponen Rigidbody dari batu
        Rigidbody rb = newRock.GetComponent<Rigidbody>();

        if (rb != null)
        {
            // 3. Hitung arah tembakan (Ke atas dengan sedikit acak ke samping)
            Vector3 launchDirection = Vector3.up;
            launchDirection.x += Random.Range(-spreadAngle, spreadAngle) / 100f;
            launchDirection.z += Random.Range(-spreadAngle, spreadAngle) / 100f;
            
            // normalize arahnya agar konsisten
            launchDirection.Normalize();

            // 4. Berikan gaya dorong (Force) layaknya ledakan
            float randomForce = Random.Range(launchForceMin, launchForceMax);
            rb.AddForce(launchDirection * randomForce, ForceMode.Impulse);

            // 5. Berikan efek putaran (Torque) biar batunya muter pas terbang
            Vector3 randomTorque = new Vector3(Random.Range(-10, 10), Random.Range(-10, 10), Random.Range(-10, 10));
            rb.AddTorque(randomTorque, ForceMode.Impulse);
        }

        // 6. Hancurkan objek batu setelah 10 detik agar game tidak lag karena kebanyakan objek
        Destroy(newRock, 15f);
    }
}
