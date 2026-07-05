using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro; 
using UnityEngine.SceneManagement; 
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("Pengaturan Misi")]
    public int targetWarga = 5;
    private int wargaSelamat = 0;
    
    [Header("Pengaturan Waktu (Detik)")]
    public float sisaWaktu = 180f; // 3 menit = 180 detik
    private bool gameSelesai = false;

    [Header("Pengaturan Scene Berikutnya")]
    public string namaSceneBerikutnya;

    [Header("Komponen UI (Tarik dari Canvas)")]
    public TextMeshProUGUI teksWarga;
    public TextMeshProUGUI teksTimer;
    public TextMeshProUGUI teksStatus;
    public Button tombolRetry; 
    public Button tombolNext;

    void Awake()
    {
        if (instance == null) instance = this;
    }

    void Start()
    {
        // Pastikan waktu game berjalan normal saat awal bermain
        Time.timeScale = 1f;

        // === TAMBAHAN: Sembunyikan kursor di awal game agar tidak mengganggu gameplay ===
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        UpdateTampilanUI();
        if (teksStatus != null) teksStatus.text = ""; 
        
        if (tombolRetry != null) tombolRetry.gameObject.SetActive(false);
        if (tombolNext != null) tombolNext.gameObject.SetActive(false);
    }

    void Update()
    {
        if (gameSelesai) return;

        if (sisaWaktu > 0)
        {
            // Menggunakan Mathf.Max agar nilai sisaWaktu TIDAK PERNAH bisa lebih kecil dari 0 (mencegah minus)
            sisaWaktu = Mathf.Max(0, sisaWaktu - Time.deltaTime);
            UpdateTampilanTimer(sisaWaktu);

            // Jika setelah dikurangi nilainya tepat menyentuh angka 0
            if (sisaWaktu <= 0f)
            {
                MisiGagal();
            }
        }
    }

    public void TambahWargaSelamat()
    {
        if (gameSelesai) return;

        wargaSelamat++;
        UpdateTampilanUI();

        if (wargaSelamat >= targetWarga)
        {
            MisiBerhasil();
        }
    }

    void UpdateTampilanUI()
    {
        if (teksWarga != null)
        {
            teksWarga.text = "Warga Selamat: " + wargaSelamat + " / " + targetWarga;
        }
    }

    void UpdateTampilanTimer(float waktuDalamDetik)
    {
        if (teksTimer != null)
        {
            float menit = Mathf.FloorToInt(waktuDalamDetik / 60);
            float detik = Mathf.FloorToInt(waktuDalamDetik % 60);
            teksTimer.text = string.Format("Sisa Waktu: {0:00}:{1:00}", menit, detik);

            if (waktuDalamDetik <= 30f)
            {
                teksTimer.color = Color.red;
            }
        }
    }

    void MisiBerhasil()
    {
        gameSelesai = true;
        
        // Memaksa tampilan timer mengunci tepat di angka sisa waktu terakhir
        UpdateTampilanTimer(sisaWaktu);

        Time.timeScale = 0f; // Hentikan pergerakan game

        // === TAMBAHAN: Lepas kunci kursor dan munculkan panah mouse agar bisa klik UI ===
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (teksStatus != null)
        {
            teksStatus.color = Color.green;
            teksStatus.text = "MISI BERHASIL!\nDesa Telah Dievakuasi!";
        }

        if (tombolRetry != null) tombolRetry.gameObject.SetActive(true);
        if (tombolNext != null) tombolNext.gameObject.SetActive(true);
    }

    void MisiGagal()
    {
        gameSelesai = true;
        sisaWaktu = 0f; // Kunci mutlak di angka 0
        
        // Paksa teks timer memperbarui tampilannya ke 00:00 secara instan
        UpdateTampilanTimer(0f);

        Time.timeScale = 0f; // Hentikan pergerakan game

        // === TAMBAHAN: Lepas kunci kursor dan munculkan panah mouse agar bisa klik UI ===
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (teksStatus != null)
        {
            teksStatus.color = Color.red;
            teksStatus.text = "MISI GAGAL!\nWaktu Evakuasi Habis.";
        }

        if (tombolRetry != null) tombolRetry.gameObject.SetActive(true);
    }

    public void KlikTombolRetry()
    {
        Time.timeScale = 1f; // Kembalikan waktu ke normal sebelum reload scene!
        string namaSceneSekarang = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(namaSceneSekarang);
    }

    public void KlikTombolNext()
    {
        Time.timeScale = 1f; 
        if (!string.IsNullOrEmpty(namaSceneBerikutnya))
        {
            SceneManager.LoadScene(namaSceneBerikutnya);
        }
        else
        {
            Debug.LogError("Nama Scene Berikutnya belum diisi di Inspector!");
        }
    }
}