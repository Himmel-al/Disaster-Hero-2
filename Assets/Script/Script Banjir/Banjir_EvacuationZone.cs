using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Banjir_EvacuationZone : MonoBehaviour
{
    [Header("Referensi Sistem")]
    public GameManagerBanjir gameManager; // Menghubungkan ke GameManager

    private void Start()
    {
        // Fitur otomatis mencari GameManager di scene jika lupa dimasukkan via Inspector
        if (gameManager == null)
        {
            gameManager = FindObjectOfType<GameManagerBanjir>();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // Memastikan yang masuk ke zona pengungsian adalah Player / Kapal
        if (other.CompareTag("Player"))
        {
            // Cari semua warga yang ada di peta game
            Banjir_NPC[] semuaWarga = FindObjectsOfType<Banjir_NPC>();
            bool adaYangTurun = false; // Penanda apakah ada warga yang turun

            foreach (Banjir_NPC warga in semuaWarga)
            {
                // Jika warga sedang mengekor/berada di perahu player, berarti mereka sampai di posko!
                if (warga.statusSaatIni == Banjir_NPC.NPCState.MengikutiPlayer)
                {
                    // Memanggil fungsi di NPC untuk berpindah posisi ke daratan/shelter
                    warga.EvakuasiSelesai(transform.position + (Random.insideUnitSphere * 2f));
                    adaYangTurun = true;
                }
            }

            // Jika benar ada warga yang turun, perintahkan GameManager untuk memindahkan
            // angka Penumpang ke angka Evakuasi Warga di UI
            if (adaYangTurun && gameManager != null)
            {
                gameManager.TurunkanPenumpangDiShelter();
            }
        }
    }
}