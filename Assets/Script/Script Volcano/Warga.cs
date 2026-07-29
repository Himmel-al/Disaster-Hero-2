using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class Warga : MonoBehaviour
{
    private NavMeshAgent agent;
    private Transform player;
    private Animator anim;
    
    // --- BARU: Referensi untuk membaca skrip PlayerMovement ---
    private PlayerMovement playerScript; 

    private bool isFollowing = false;
    private bool playerInRange = false;

    [Header("Sistem Panik Otomatis")]
    public float radiusAreaPanik = 20f; 
    public float waktuGantiArah = 3f;    
    private float timerPanik;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponentInChildren<Animator>();

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) 
        {
            player = playerObj.transform;
            // --- BARU: Mengambil komponen PlayerMovement dari pemain ---
            playerScript = playerObj.GetComponent<PlayerMovement>();
        }

        timerPanik = waktuGantiArah;
    }

    void Update()
    {
        // JIKA BELUM TERTANGKAP: Warga otomatis berlari panik acak di desa
        if (!isFollowing)
        {
            BerlariPanikOtomatis();
        }
        // JIKA SUDAH TERTANGKAP: Warga berbalik mengikuti pemain ke mobil
        else if (isFollowing && player != null && agent != null)
        {
            agent.SetDestination(player.position);
        }

        // KONTROL ANIMASI
        if (anim != null && agent != null)
        {
            float kecepatanSaatIni = agent.velocity.magnitude;
            anim.SetFloat("Speed", kecepatanSaatIni);
        }

        // --- BARU: Cek apakah tombol Interaksi (E di PC ATAU Tombol di Layar HP) ditekan ---
        bool tekanInteraksi = Input.GetKeyDown(KeyCode.E);
        if (playerScript != null && playerScript.isInteraksiDitekan)
        {
            tekanInteraksi = true;
        }

        // MEKANIK MENYELAMATKAN: Jika pemain dekat dan tombol Interaksi ditekan
        if (playerInRange && tekanInteraksi && !isFollowing)
        {
            isFollowing = true;
            agent.speed = 5f; // Naikkan kecepatan lari warga
            Debug.Log("Warga: Terima kasih sudah menangkap saya! Mari ke mobil!");
        }
    }

    void BerlariPanikOtomatis()
    {
        timerPanik += Time.deltaTime;

        if (timerPanik >= waktuGantiArah)
        {
            Vector3 titikAcak = transform.position + Random.insideUnitSphere * radiusAreaPanik;
            NavMeshHit hit;

            if (NavMesh.SamplePosition(titikAcak, out hit, radiusAreaPanik, 1))
            {
                agent.SetDestination(hit.position);
            }

            timerPanik = Random.Range(0f, 1f); 
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            Debug.Log("Warga Terkejar! Tekan E (atau tombol UI) untuk mengamankannya!");
        }
        
        if (other.CompareTag("MobilEvakuasi") && isFollowing)
        {
            Debug.Log("Warga mencoba naik ke bak Mobil Evakuasi!");

            if (MobilEvakuasi.instance != null)
            {
                Transform slotDuduk = MobilEvakuasi.instance.DapatkanKursiKosong();

                if (slotDuduk != null)
                {
                    if (agent != null) agent.enabled = false;
                    isFollowing = false;

                    transform.SetParent(slotDuduk);
                    transform.localPosition = Vector3.zero;
                    transform.localRotation = Quaternion.identity;

                    if (anim != null)
                    {
                        anim.SetFloat("Speed", 0f);       
                        anim.SetBool("IsSitting", true);   
                        anim.speed = Random.Range(0.8f, 1.2f);
                        anim.Play("mixamo.com", 0, Random.Range(0f, 1f));
                    }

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
                Debug.LogWarning("Skrip MobilEvakuasi belum dipasang atau instance-nya belum aktif!");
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