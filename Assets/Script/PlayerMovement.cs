using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public CharacterController controller;
    public Transform cam; // Tarik 'Main Camera' ke sini
    public float speed = 6f;
    public float gravity = -9.81f;
    
    [Header("Rotation Settings")]
    public float turnSmoothTime = 0.1f;
    float turnSmoothVelocity;

    Vector3 velocity;

    // --- BARU: Variabel untuk Animator ---
    private Animator anim;

    void Start()
    {
        // Mengunci kursor mouse
        Cursor.lockState = CursorLockMode.Locked;

        // --- BARU: Mengambil komponen Animator di badan karakter saat mulai ---
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        // 1. Logika Gravitasi Dasar
        if (controller.isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);

        // 2. Mengambil Input Keyboard (WASD)
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        Vector3 direction = new Vector3(horizontal, 0f, vertical).normalized;

        // 3. Logika Pergerakan & Rotasi Badan Karakter
        if (direction.magnitude >= 0.1f)
        {
            // Menghitung sudut rotasi berdasarkan arah kamera
            float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg + cam.eulerAngles.y;
            
            // Membuat karakter berputar halus ke arah tujuan
            float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref turnSmoothVelocity, turnSmoothTime);
            transform.rotation = Quaternion.Euler(0f, angle, 0f);

            // Menggerakkan karakter ke arah hadap yang benar
            Vector3 moveDir = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
            controller.Move(moveDir.normalized * speed * Time.deltaTime);
        }

        // --- BARU: Mengatur Animasi ---
        // direction.magnitude bernilai 0 jika tidak ada tombol ditekan, dan 1 jika ditekan.
        // Kita kirimkan nilai ini ke parameter "Speed" di Blend Tree dengan transisi halus (0.1f).
        anim.SetFloat("Speed", direction.magnitude, 0.1f, Time.deltaTime);
    }
}