using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WargaBanjir : MonoBehaviour
{
    // Variabel untuk menandai apakah warga ini sudah diselamatkan atau belum
    public bool sudahDievakuasi = false;

    public void AmbilWarga()
    {
        sudahDievakuasi = true;
        
        // Di sini kamu bisa menambahkan visual otomatis, contohnya:
        // 1. Membuatnya tidak terlihat:
        gameObject.GetComponent<SpriteRenderer>().enabled = false;
        
        // 2. Atau mematikan Collider-nya lewat skrip ini:
        gameObject.GetComponent<Collider2D>().enabled = false;
    }
}
