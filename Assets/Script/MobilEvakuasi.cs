using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MobilEvakuasi : MonoBehaviour
{
    public static MobilEvakuasi instance;

    [Header("Daftar Kursi di Bak")]
    public Transform[] daftarKursi; // Kita akan tarik Kursi 1-5 ke sini nanti
    
    private int kursiTerisi = 0;

    private void Awake()
    {
        if (instance == null) instance = this;
    }

    // Fungsi untuk memberikan kursi yang masih kosong
    public Transform DapatkanKursiKosong()
    {
        if (kursiTerisi < daftarKursi.Length)
        {
            Transform slot = daftarKursi[kursiTerisi];
            kursiTerisi++;
            return slot;
        }
        return null; // Jika mobil sudah penuh 5 orang
    }
}
