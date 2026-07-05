using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;

public class CameraShake : MonoBehaviour
{
    [SerializeField] private CinemachineImpulseSource impulseSource;
    [SerializeField] private float delayInSeconds = 30f;

    private float timer = 0f;
    private bool hasShaken = false;

    void Update()
    {
        // Jika kamera sudah bergetar, jangan jalankan timer lagi
        if (hasShaken) return;

        timer += Time.deltaTime;

        if (timer >= delayInSeconds)
        {
            TriggerShake();
        }
    }

    void TriggerShake()
    {
        if (impulseSource != null)
        {
            // Memicu getaran kamera
            impulseSource.GenerateImpulse();
        }
        
        hasShaken = true;
    }
}
