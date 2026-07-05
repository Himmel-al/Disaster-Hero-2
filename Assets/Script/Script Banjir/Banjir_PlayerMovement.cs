using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(CapsuleCollider))]
public class Banjir_PlayerMovement : MonoBehaviour
{
    [Header("Pengaturan Pergerakan")]
    public float moveSpeed = 5f;
    public float rotationSpeed = 720f;
    public float jumpForce = 5f; 

    [Header("Pengaturan Keluar Kapal (Realistis)")]
    public float doronganKeluarKapal = 2f; 

    [Header("Referensi")]
    public Transform cameraTransform;

    // --- BARU: Referensi Mobile ---
    [Header("Mobile UI")]
    public Joystick movementJoystick;
    private bool btnLompatDitekan;
    private bool btnInteraksiDitekan;

    private Rigidbody rb;
    private Animator animator;
    private CapsuleCollider capsuleCollider;
    private Vector3 moveDirection;

    private bool isGrounded;
    private bool isSitting = false;
    
    private float jumpCooldown = 0.3f;
    private float jumpTimer = 0f;

    private Banjir_BoatController nearBoat;     
    private Banjir_BoatController drivingBoat;  

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();
        capsuleCollider = GetComponent<CapsuleCollider>();

        Cursor.lockState = CursorLockMode.None; // Buka kursor untuk testing PC
        rb.freezeRotation = true;

        if (animator != null) animator.applyRootMotion = false;
    }

    void Update()
    {
        if (jumpTimer > 0) jumpTimer -= Time.deltaTime;

        if (isSitting && drivingBoat != null)
        {
            if (Input.GetButtonDown("Jump") || btnLompatDitekan)
            {
                ExitBoat();
            }
            ResetTombolMobile();
            return; 
        }

        Vector3 feetPosition = transform.position + transform.up * (capsuleCollider.center.y - (capsuleCollider.height / 2f));
        Vector3 checkCenter = feetPosition + Vector3.up * 0.05f;
        float checkRadius = capsuleCollider.radius * 0.8f;

        Collider[] colliders = Physics.OverlapSphere(checkCenter, checkRadius + 0.1f);
        isGrounded = false;

        foreach (var col in colliders)
        {
            if (col.transform != transform && !col.transform.IsChildOf(transform) && !col.isTrigger)
            {
                isGrounded = true;
                break;
            }
        }
        
        animator.SetBool("IsGrounded", isGrounded);

        // --- BARU: Logika Tombol Interaksi ---
        if (nearBoat != null && (Input.GetKeyDown(KeyCode.C) || btnInteraksiDitekan))
        {
            EnterBoat(nearBoat);
            ResetTombolMobile();
            return;
        }

        // --- BARU: Logika Tombol Lompat ---
        if ((Input.GetButtonDown("Jump") || btnLompatDitekan) && isGrounded && jumpTimer <= 0f)
        {
            rb.velocity = new Vector3(rb.velocity.x, 0f, rb.velocity.z);
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            animator.SetTrigger("Jump");
            jumpTimer = jumpCooldown; 
        }

        // --- BARU: Joystick Analog ---
        float horizontal = 0f;
        float vertical = 0f;

        if (movementJoystick != null && (movementJoystick.Horizontal != 0 || movementJoystick.Vertical != 0))
        {
            horizontal = movementJoystick.Horizontal;
            vertical = movementJoystick.Vertical;
        }
        else
        {
            horizontal = Input.GetAxis("Horizontal");
            vertical = Input.GetAxis("Vertical");
        }

        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;
        forward.y = 0f; 
        right.y = 0f;
        forward.Normalize();
        right.Normalize();

        moveDirection = (forward * vertical + right * horizontal).normalized;

        float speed = moveDirection.magnitude;
        animator.SetBool("IsMoving", speed > 0.1f);
        animator.SetFloat("Speed", speed);

        ResetTombolMobile();
    }

    void FixedUpdate()
    {
        if (isSitting) return; 

        if (moveDirection.magnitude > 0.1f)
        {
            rb.MovePosition(rb.position + moveDirection * moveSpeed * Time.fixedDeltaTime);
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime);
        }
    }

    private void EnterBoat(Banjir_BoatController boat)
    {
        isSitting = true;
        drivingBoat = boat;
        drivingBoat.SetDriver(true);

        rb.isKinematic = true;
        GetComponent<Collider>().enabled = false;

        transform.SetParent(boat.seatPoint);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;

        animator.SetBool("IsSitting", true);
        animator.SetBool("IsMoving", false);
        animator.SetFloat("Speed", 0f);

        nearBoat = null; 
    }

    private void ExitBoat()
    {
        isSitting = false;
        animator.SetBool("IsSitting", false);
        
        Banjir_BoatController kapalLama = drivingBoat;
        transform.SetParent(null);

        transform.position = kapalLama.transform.position + (kapalLama.transform.up * 0.4f) + (kapalLama.transform.forward * 0.35f);

        rb.isKinematic = false;
        GetComponent<Collider>().enabled = true;

        Vector3 arahLangkahTurun = kapalLama.transform.up * 0.3f + kapalLama.transform.forward * 0.8f;
        rb.velocity = Vector3.zero; 
        rb.AddForce(arahLangkahTurun * doronganKeluarKapal, ForceMode.Impulse);
        
        animator.SetTrigger("Jump");

        nearBoat = null; 
        kapalLama.SetDriver(false);
        drivingBoat = null;
        
        jumpTimer = jumpCooldown;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isSitting) return;
        Banjir_BoatController boat = other.GetComponentInParent<Banjir_BoatController>();
        if (boat != null) nearBoat = boat;
    }

    private void OnTriggerExit(Collider other)
    {
        Banjir_BoatController boat = other.GetComponentInParent<Banjir_BoatController>();
        if (boat != null && boat == nearBoat) nearBoat = null;
    }

    // ==========================================
    // FUNGSI KHUSUS UNTUK TOMBOL MOBILE UI
    // ==========================================
    public void TekanLompatMobile()
    {
        btnLompatDitekan = true;
    }

    public void TekanInteraksiMobile()
    {
        btnInteraksiDitekan = true;
    }

    private void ResetTombolMobile()
    {
        btnLompatDitekan = false;
        btnInteraksiDitekan = false;
    }
}