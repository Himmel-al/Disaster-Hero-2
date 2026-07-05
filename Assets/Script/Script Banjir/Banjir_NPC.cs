using UnityEngine;

public class Banjir_NPC : MonoBehaviour
{
    public enum NPCState { Terjebak, MengikutiPlayer, DiDalamKapal, SudahSelamat }
    [Header("Status Warga")]
    public NPCState statusSaatIni = NPCState.Terjebak;

    [Header("Pengaturan Pergerakan")]
    public float kecepatanJalan = 5f;
    public float jarakBerhenti = 2f;

    private Transform playerTransform;
    private Banjir_BoatController kapal;
    private Transform kursiGua;
    private Collider npcCollider;
    private Rigidbody npcRb;
    private Animator animator;

    // TAMBAHAN: Variabel untuk menghubungkan NPC dengan UI Manager
    private GameManagerBanjir gameManager; 

    private float cooldownMasukKapal = 0f;

    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) playerTransform = playerObj.transform;

        kapal = FindObjectOfType<Banjir_BoatController>();
        
        // TAMBAHAN: Mencari GameManager otomatis saat game dimulai
        gameManager = FindObjectOfType<GameManagerBanjir>(); 

        npcCollider = GetComponent<Collider>();
        npcRb = GetComponent<Rigidbody>();
        animator = GetComponentInChildren<Animator>();

        if (animator != null)
        {
            animator.speed = Random.Range(0.85f, 1.15f);
        }

        SetSemuaAnimasiFalse();

        if (animator != null && statusSaatIni == NPCState.Terjebak)
        {
            animator.SetBool("IsWaving", true);
        }
    }

    void Update()
    {
        if (cooldownMasukKapal > 0f)
        {
            cooldownMasukKapal -= Time.deltaTime;
        }

        switch (statusSaatIni)
        {
            case NPCState.Terjebak:
                DeteksiInputPenyelamatan();
                break;
            case NPCState.MengikutiPlayer:
                AksiMengikutiTarget(playerTransform.position);
                DeteksiDekatKapal();
                break;
            case NPCState.DiDalamKapal:
                break;
            case NPCState.SudahSelamat:
                break;
        }
    }

    void DeteksiInputPenyelamatan()
    {
        if (playerTransform == null) return;

        float jarakKePlayer = Vector3.Distance(transform.position, playerTransform.position);

        if (jarakKePlayer < 3f)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                int totalWargaIkut = 0;
                Banjir_NPC[] semuaWarga = FindObjectsOfType<Banjir_NPC>();

                foreach (Banjir_NPC w in semuaWarga)
                {
                    if (w.statusSaatIni == NPCState.MengikutiPlayer || w.statusSaatIni == NPCState.DiDalamKapal)
                    {
                        totalWargaIkut++;
                    }
                }

                if (kapal != null && totalWargaIkut >= kapal.passengerSeats.Length)
                {
                    Debug.Log("Warga: Maaf, kapasitas perahu sudah penuh!");
                    return;
                }
                
                statusSaatIni = NPCState.MengikutiPlayer;

                if (npcRb != null)
                {
                    npcRb.isKinematic = false;
                    npcRb.useGravity = true;
                }

                SetSemuaAnimasiFalse();

                if (animator != null) animator.SetBool("IsMoving", true);
            }
        }
    }

    void AksiMengikutiTarget(Vector3 posisiTarget)
    {
        float jarak = Vector3.Distance(transform.position, posisiTarget);
        if (jarak > jarakBerhenti)
        {
            Vector3 arah = (posisiTarget - transform.position).normalized;
            arah.y = 0;
            if (arah != Vector3.zero) transform.forward = arah;
            transform.position += arah * kecepatanJalan * Time.deltaTime;
        }

        if (animator != null && !animator.GetBool("IsMoving"))
        {
            animator.SetBool("IsMoving", true);
        }
    }

    void DeteksiDekatKapal()
    {
        if (cooldownMasukKapal > 0f) return;
        if (kapal == null) return;

        float jarakKeKapal = Vector3.Distance(transform.position, kapal.transform.position);
        if (jarakKeKapal < 4f)
        {
            Transform kursiKosong = kapal.AmbilKursiKosong(this);
            if (kursiKosong != null)
            {
                kursiGua = kursiKosong;
                statusSaatIni = NPCState.DiDalamKapal;
                if (npcCollider != null) npcCollider.enabled = false;
                if (npcRb != null) npcRb.isKinematic = true;
                transform.SetParent(kursiGua);
                transform.localPosition = Vector3.zero;
                transform.localRotation = Quaternion.identity;
                
                SetSemuaAnimasiFalse();
                if (animator != null) animator.SetBool("IsSitting", true);

                // TAMBAHAN: Lapor ke GameManager bahwa penumpang bertambah!
                if (gameManager != null)
                {
                    gameManager.TambahPenumpang();
                }
            }
        }
    }

    public void TurunDariKapal(int urutan = 0)
    {
        if (statusSaatIni == NPCState.DiDalamKapal)
        {
            statusSaatIni = NPCState.MengikutiPlayer;
            Vector3 arahKeluar = (transform.position - kapal.transform.position).normalized;
            arahKeluar.y = 0;
            if (arahKeluar == Vector3.zero) arahKeluar = playerTransform.right;
            
            transform.SetParent(null);
            kursiGua = null;

            if (npcRb != null)
            {
                npcRb.isKinematic = false;
                npcRb.velocity = Vector3.zero;
                npcRb.angularVelocity = Vector3.zero;
            }
            if (npcCollider != null) npcCollider.enabled = true;

            Vector3 geserSamping = playerTransform.right * (urutan * 1.5f);
            Vector3 posisiTujuan = playerTransform.position + (arahKeluar * 2f) + geserSamping;

            transform.position = new Vector3(posisiTujuan.x, playerTransform.position.y, posisiTujuan.z);

            SetSemuaAnimasiFalse();
            if (animator != null) animator.SetBool("IsMoving", true);

            cooldownMasukKapal = 4f;
        }
    }

    public void EvakuasiSelesai(Vector3 titikAman)
    {
        statusSaatIni = NPCState.SudahSelamat;
        transform.SetParent(null);
        if (npcCollider != null) npcCollider.enabled = true;
        if (npcRb != null) npcRb.isKinematic = false;
        transform.position = titikAman;
        
        SetSemuaAnimasiFalse();
        if (animator != null) animator.SetBool("IsSitting", true);
    }

    private void SetSemuaAnimasiFalse()
    {
        if (animator == null) return;
        animator.SetBool("IsWaving", false);
        animator.SetBool("IsMoving", false);
        animator.SetBool("IsSitting", false);
    }
}