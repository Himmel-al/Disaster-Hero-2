using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PanduanManager : MonoBehaviour
{
    [System.Serializable]
    public class SlidePanduan
    {
        public string judul;
        [TextArea(3, 5)]
        public string deskripsi;
        
    }

    [Header("UI Panel Reference")]
    public GameObject panduanPanel;

    [Header("UI Elements Reference")]
    public TextMeshProUGUI txtJudul;
    public TextMeshProUGUI txtDeskripsi;

    private int currentSlideIndex = 0;

    private void Start()
    {
        // Sembunyikan panel saat awal permainan
        if (panduanPanel != null)
            panduanPanel.SetActive(false);
    }

    // Dipanggil saat tombol "Cara Bermain" di Main Menu diklik
    public void BukaPanduan()
    {
        panduanPanel.SetActive(true);
        currentSlideIndex = 0;
    }

    // Dipanggil saat tombol "Close" (X) diklik
    public void TutupPanduan()
    {
        panduanPanel.SetActive(false);
    }


}