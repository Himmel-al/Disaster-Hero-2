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

    [Header("Mobile UI")]
    public Joystick joystick;

    void Start()
    {
        // Mengunci kursor mouse
        // Cursor.lockState = CursorLockMode.Locked;

        // --- BARU: Mengambil komponen Animator di badan karakter saat mulai ---
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        if (controller.isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);

        // --- BARU: Input Gabungan (Joystick Mobile & Keyboard PC) ---
        float horizontal = 0f;
        float vertical = 0f;

        if (joystick != null && (joystick.Horizontal != 0 || joystick.Vertical != 0))
        {
            horizontal = joystick.Horizontal;
            vertical = joystick.Vertical;
        }
        else
        {
            horizontal = Input.GetAxisRaw("Horizontal");
            vertical = Input.GetAxisRaw("Vertical");
        }

        Vector3 direction = new Vector3(horizontal, 0f, vertical).normalized;

        if (direction.magnitude >= 0.1f)
        {
            float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg + cam.eulerAngles.y;
            float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref turnSmoothVelocity, turnSmoothTime);
            transform.rotation = Quaternion.Euler(0f, angle, 0f);

            Vector3 moveDir = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
            controller.Move(moveDir.normalized * speed * Time.deltaTime);
        }

        anim.SetFloat("Speed", direction.magnitude, 0.1f, Time.deltaTime);
    }
}