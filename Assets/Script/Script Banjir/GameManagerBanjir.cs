using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManagerBanjir : MonoBehaviour
{
    [Header("UI Text Elements")]
    public TextMeshProUGUI wargaText;
    public TextMeshProUGUI penumpangText;
    public TextMeshProUGUI waktuText;

    [Header("UI Kemenangan")] // TAMBAHAN UNTUK WIN SCREEN
    public GameObject winPanel;
    public string namaSceneMainMenu = "Main Menu";

    [Header("Game Data Variables")]
    private int wargaDievakuasi = 0;
    private int totalWarga = 4;
    private int jumlahPenumpang = 0;
    private int kapasitasPenumpang = 2;

    [Header("UI Game Over")]
    public GameObject gameOverPanel;

    private float waktuSisa = 240f; 
    private bool gameAktif = true;

    void Start()
    {
        if (winPanel != null) winPanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);

        Time.timeScale = 1f;

        // Jalankan update UI pertama kali saat game dimulai
        UpdateUITeks();
    }

    void Update()
    {
        if (gameAktif)
        {
            // Waktu otomatis berkurang setiap detik
            if (waktuSisa > 0)
            {
                waktuSisa -= Time.deltaTime;
                DisplayWaktu(waktuSisa);
            }
            else
            {
                // Jika waktu menyentuh 0
                waktuSisa = 0;
                DisplayWaktu(waktuSisa);
            }
        }
    }

    void UpdateUITeks()
    {
        wargaText.text = "Evakuasi Warga : " + wargaDievakuasi + " / " + totalWarga;
        penumpangText.text = "Penumpang : " + jumlahPenumpang + " / " + kapasitasPenumpang;
    }

    // Fungsi otomatis mengubah detik menjadi format UI (00.00)
    void DisplayWaktu(float waktuKeDetik)
    {
        float menit = Mathf.FloorToInt(waktuKeDetik / 60);
        float detik = Mathf.FloorToInt(waktuKeDetik % 60);
        
        // Mengubah teks ke format menit:detik (contoh: 01.15)
        waktuText.text = string.Format("Waktu : {0:00}.{1:00}", menit, detik);
    }

    // --- FUNGSI UNTUK DIPANGGIL SAAT GAMEPLAY BERJALAN ---

    // Panggil fungsi ini jika pemain berhasil menaikkan penumpang/menyelamatkan warga
    public void TambahPenumpang()
    {
        if (jumlahPenumpang < kapasitasPenumpang)
        {
            jumlahPenumpang++;
            UpdateUITeks(); // UI otomatis terupdate
        }
    }

    public void SuksesEvakuasiWarga()
    {
        if (wargaDievakuasi < totalWarga)
        {
            wargaDievakuasi++;
            UpdateUITeks(); // UI otomatis terupdate
        }
    }

    public void TurunkanPenumpangDiShelter()
    {
        // Jika game masih aktif dan ada penumpang di dalam kendaraan
        if (gameAktif && jumlahPenumpang > 0)
        {
            // Selama masih ada penumpang DAN kuota warga yang harus dievakuasi belum penuh
            while (jumlahPenumpang > 0 && wargaDievakuasi < totalWarga)
            {   
                jumlahPenumpang--;    // Penumpang turun dari mobil satu per satu
                wargaDievakuasi++;   // Jumlah warga yang sukses dievakuasi bertambah
            }

            // Update UI secara otomatis setelah perhitungan selesai
            UpdateUITeks();

            // Cek apakah game menang
            if (wargaDievakuasi == totalWarga)
            {
                GameMenang();
            }
        }
    }

    void GameMenang()
    {
        gameAktif = false;
        
        // Munculkan panel UI Menang
        if (winPanel != null)
        {
            winPanel.SetActive(true);
        }

        // Hentikan waktu permainan (Game berhenti total)
        Time.timeScale = 0f; 

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // Fungsi ini akan dipanggil oleh Tombol UI "Main Menu"
    public void KembaliKeMainMenu()
    {
        // Normalkan waktu kembali sebelum pindah scene agar tidak freeze di menu
        Time.timeScale = 1f; 
        
        // Load scene utama
        SceneManager.LoadScene(namaSceneMainMenu);
    }

    public void GameOver()
    {
        gameAktif = false;
        
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }

        Time.timeScale = 0f; // Hentikan waktu permainan
        
        // Membuka kunci kursor agar bisa klik tombol Coba Lagi / Main Menu
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void UlangiLevel()
    {
        Time.timeScale = 1f; 
        // Mengulang scene yang sedang aktif saat ini
        SceneManager.LoadScene(SceneManager.GetActiveScene().name); 
    }
}
