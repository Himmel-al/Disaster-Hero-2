using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerBanjirHealth : MonoBehaviour
{
    [Header("Pengaturan Darah")]
    public int maxHealth = 100;
    private int currentHealth;

    [Header("Referensi")]
    public HealthBar healthBar; // Mengambil skrip HealthBar milikmu
    public GameManagerBanjir gameManager; // Mengambil skrip GameManager

    [Header("Pengaturan Pengurangan Darah")]
    public int damagePerHit = 2; // Berkurang 2
    public float damageInterval = 0.5f; // Berkurang setiap 0.5 detik saat di air
    private float timer = 0f;

    void Start()
    {
        currentHealth = maxHealth;
        
        if (healthBar != null)
        {
            healthBar.SetMaxHealth(maxHealth);
        }
    }

    public void KurangiDarah(int damage)
    {
        currentHealth -= damage;
        
        if (healthBar != null)
        {
            healthBar.SetHealth(currentHealth);
        }

        // Jika darah habis
        if (currentHealth <= 0)
        {
            currentHealth = 0;
            KarakterMati();
        }
    }

    void KarakterMati()
    {
        if (gameManager != null)
        {
            gameManager.GameOver(); // Panggil fungsi Game Over di GameManager
        }
    }

    // Mendeteksi jika pemain TERUS BERADA di dalam air
    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("AirBanjir"))
        {
            // Timer berjalan selama di air
            timer += Time.deltaTime;

            // Jika sudah mencapai interval (0.5 detik), kurangi darah
            if (timer >= damageInterval)
            {
                KurangiDarah(damagePerHit);
                timer = 0f; // Reset timer
            }
        }
    }
}
