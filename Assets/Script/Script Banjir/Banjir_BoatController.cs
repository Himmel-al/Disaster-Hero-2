using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(Rigidbody))]
public class Banjir_BoatController : MonoBehaviour
{
    [Header("Pengaturan Kecepatan")]
    public float boatSpeed = 15f;
    public float turnSpeed = 100f;

    [Header("Titik Posisi Duduk")]
    public Transform seatPoint;

    [Header("Titik Kursi Penumpang (Warga)")]
    public Transform[] passengerSeats;
    private List<Banjir_NPC> passengersOnBoard = new List<Banjir_NPC>();

    [Header("STATUS KAPAL")]
    public bool hasDriver = false;

    // --- BARU: Referensi Mobile ---
    [Header("Mobile UI")]
    public Joystick boatJoystick; 

    private Rigidbody rb;
    private float moveInput;
    private float turnInput;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        rb.drag = 1f;
        rb.angularDrag = 2f;
    }

    void Update()
    {
        if (!hasDriver)
        {
            moveInput = 0;
            turnInput = 0;
            return;
        }

        // --- BARU: Input Gabungan ---
        if (boatJoystick != null && (boatJoystick.Horizontal != 0 || boatJoystick.Vertical != 0))
        {
            moveInput = boatJoystick.Vertical;
            turnInput = boatJoystick.Horizontal;
        }
        else
        {
            moveInput = Input.GetAxis("Vertical");    
            turnInput = Input.GetAxis("Horizontal");  
        }

        if (Mathf.Abs(turnInput) > 0.05f)
        {
            transform.Rotate(0f, turnInput * turnSpeed * Time.deltaTime, 0f);
        }
    }

    void FixedUpdate()
    {
        if (!hasDriver)
        {
            rb.velocity = new Vector3(rb.velocity.x * 0.9f, rb.velocity.y, rb.velocity.z * 0.9f);
            return;
        }

        if (Mathf.Abs(moveInput) > 0.05f)
        {
            Vector3 arahMaju = transform.forward * moveInput * boatSpeed;
            rb.velocity = new Vector3(arahMaju.x, rb.velocity.y, arahMaju.z);
        }
        else
        {
            rb.velocity = new Vector3(rb.velocity.x * 0.95f, rb.velocity.y, rb.velocity.z * 0.95f);
        }
    }

    public void SetDriver(bool state)
    {
        hasDriver = state;
        if (!state)
        {
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            TurunkanSemuaWarga();
        }
    }

    public Transform AmbilKursiKosong(Banjir_NPC npc)
    {
        if (passengersOnBoard.Count >= passengerSeats.Length) return null;

        if (!passengersOnBoard.Contains(npc))
        {
            passengersOnBoard.Add(npc);
            return passengerSeats[passengersOnBoard.Count - 1];
        }
        return null;
    }

    public void TurunkanSemuaWarga()
    {
        for (int i = 0; i < passengersOnBoard.Count; i++)
        {
            if (passengersOnBoard[i] != null)
            {
                passengersOnBoard[i].TurunDariKapal(i); 
            }
        }
        passengersOnBoard.Clear();
    }
}