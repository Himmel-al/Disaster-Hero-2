using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class Warga : MonoBehaviour
{
    private NavMeshAgent agent;
    private Transform player;
    private Animator anim;

    private bool isFollowing = false;
    private bool playerInRange = false;

    [Header("Sistem Panik Otomatis")]
    public float radiusAreaPanik = 15f; // Seberapa jauh warga berlari acak
    public float waktuGantiArah = 2f;    // Setiap berapa detik warga ganti arah lari
    private float timerPanik;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponentInChildren<Animator>();

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) player = playerObj.transform;

        timerPanik = waktuGantiArah;
    }

    void Update()
    {
        // JIKA BELUM TERTANGKAP: Warga otomatis berlari panik acak di desa
        if (!isFollowing)
        {
            BerlariPanikOtomatis();
        }
        // JIKA SUDAH TERTANGKAP (Ditekan E): Warga berbalik mengikuti pemain ke mobil
        else if (isFollowing && player != null && agent != null)
        {
            agent.SetDestination(player.position);
        }

        // KONTROL ANIMASI: Otomatis memutar animasi lari selama NavMesh Agent bergerak
        if (anim != null && agent != null)
        {
            float kecepatanSaatIni = agent.velocity.magnitude;
            anim.SetFloat("Speed", kecepatanSaatIni);
        }

        // MEKANIK MENYELAMATKAN: Jika pemain sudah dekat dan menekan E
        if (playerInRange && Input.GetKeyDown(KeyCode.E) && !isFollowing)
        {
            isFollowing = true;
            agent.speed = 5f; // Naikkan kecepatan lari warga saat mengikuti pemain agar tidak tertinggal
            Debug.Log("Warga: Terima kasih sudah menangkap saya! Mari ke mobil!");
        }
    }

    // Fungsi membuat AI mencari titik acak di NavMesh untuk diserbu (efek panik)
    void BerlariPanikOtomatis()
    {
        timerPanik += Time.deltaTime;

        if (timerPanik >= waktuGantiArah)
        {
            // Cari titik acak di sekitar posisi warga saat ini
            Vector3 titikAcak = transform.position + Random.insideUnitSphere * radiusAreaPanik;
            NavMeshHit hit;

            // Validasi apakah titik acak tersebut berada di dalam area biru NavMesh
            if (NavMesh.SamplePosition(titikAcak, out hit, radiusAreaPanik, 1))
            {
                agent.SetDestination(hit.position);
            }

            // Reset timer dengan sedikit variasi waktu acak agar tidak kaku
            timerPanik = Random.Range(0f, 1f); 
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            Debug.Log("Warga Terkejar! Tekan E untuk mengamankannya!");
        }
        
        // DISESUAIKAN DISINI: Logika naik ke bak mobil PMI dan duduk otomatis (Tidak di-Destroy)
        if (other.CompareTag("MobilEvakuasi") && isFollowing)
        {
            Debug.Log("Warga mencoba naik ke bak Mobil Evakuasi!");

            if (MobilEvakuasi.instance != null)
            {
                // Minta jatah titik kursi kosong dari mobil
                Transform slotDuduk = MobilEvakuasi.instance.DapatkanKursiKosong();

                if (slotDuduk != null)
                {
                    // 1. Matikan NavMeshAgent agar warga tidak berjalan/mengejar player lagi
                    if (agent != null) agent.enabled = false;
                    isFollowing = false;

                    // 2. Pindahkan warga agar menjadi anak (child) dari titik kursi mobil
                    transform.SetParent(slotDuduk);
                    
                    // Reset posisi & rotasi lokal agar pas menempel di titik kursi gaib
                    transform.localPosition = Vector3.zero;
                    transform.localRotation = Quaternion.identity;

                    // 3. Matikan animasi lari, nyalakan animasi duduk dengan variasi acak
                    if (anim != null)
                    {
                        anim.SetFloat("Speed", 0f);       // Menghentikan animasi lari
                        anim.SetBool("IsSitting", true);   // Memicu transisi animasi duduk di Animator

                        // === MODIFIKASI VARIASI GERAKAN SITTING ===
                        // Mengacak kecepatan putaran animasi duduk warga (antara 0.8x sampai 1.2x)
                        anim.speed = Random.Range(0.8f, 1.2f);

                        // Memaksa animasi bermain dari timeline detik acak (0f = awal, 1f = akhir animasi)
                        // PENTING: Ganti "mixamo.com" jika nama state di Animator-mu berbeda!
                        anim.Play("mixamo.com", 0, Random.Range(0f, 1f));
                        // ==========================================
                    }

                    // 4. Melapor ke GameManager bahwa warga selamat bertambah
                    if (GameManager.instance != null)
                    {
                        GameManager.instance.TambahWargaSelamat();
                    }
                }
                else
                {
                    Debug.Log("Mobil sudah penuh, tidak ada kursi kosong!");
                }
            }
            else
            {
                Debug.LogWarning("Peringatan: Skrip MobilEvakuasi belum dipasang di objek mobil atau instance-nya belum aktif!");
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
        }
    }
}