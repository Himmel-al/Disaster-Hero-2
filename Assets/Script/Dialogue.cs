using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Dialogue : MonoBehaviour
{
   [Header("UI References")]
    [SerializeField] private TextMeshProUGUI textDisplay; // Tarik objek 'Text' ke sini
    [SerializeField] private CanvasGroup canvasGroup;    // Tarik objek 'DialogueBox' ke sini

    [Header("Settings")]
    [TextArea(3, 5)]
    [SerializeField] private string fullText;
    [SerializeField] private float typingSpeed = 0.2f;   // Kecepatan per kata
    [SerializeField] private float fadeDuration = 1f;    // Durasi fade in/out
    [SerializeField] private float displayDuration = 2f; // Lamanya dialog tampil sebelum hilang

    private string[] words;
    private bool isTyping = false;
    private bool cancelTyping = false;

    void Start()
    {
        // Pecah teks berdasarkan spasi menjadi kata-kata
        words = fullText.Split(' ');
        
        // Setup awal: Teks kosong dan DialogueBox transparan (tidak terlihat)
        textDisplay.text = "";
        canvasGroup.alpha = 0f;

        // Mulai sequence dialog otomatis saat game dimulai
        StartCoroutine(PlayDialogueSequence());
    }

    void Update()
    {
        // Deteksi klik mouse kiri atau tombol Space untuk langsung memunculkan semua teks
        if ((Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space)) && isTyping)
        {
            cancelTyping = true;
        }
    }

    IEnumerator PlayDialogueSequence()
    {
        // 1. FADE IN (Memunculkan DialogueBox + Text dari transparan ke solid)
        yield return StartCoroutine(Fade(0f, 1f));

        // 2. EFEK MENGETIK (Satu kata demi satu kata)
        isTyping = true;
        textDisplay.text = "";

        for (int i = 0; i < words.Length; i++)
        {
            if (cancelTyping)
            {
                // Jika di-klik, langsung tampilkan seluruh kalimat dan hentikan animasi mengetik
                textDisplay.text = fullText;
                break;
            }

            textDisplay.text += words[i] + " ";
            yield return new WaitForSeconds(typingSpeed);
        }

        isTyping = false;

        // 3. DIAM SEBENTAR (Menunggu player membaca teks)
        yield return new WaitForSeconds(displayDuration);

        // 4. FADE OUT (Menghilangkan DialogueBox + Text secara halus)
        yield return StartCoroutine(Fade(1f, 0f));
    }

    // Fungsi Logika Fade menggunakan nilai Alpha dari Canvas Group
    IEnumerator Fade(float startAlpha, float endAlpha)
    {
        float elapsedTime = 0f;
        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(startAlpha, endAlpha, elapsedTime / fadeDuration);
            yield return null;
        }
        canvasGroup.alpha = endAlpha;
    }
}
