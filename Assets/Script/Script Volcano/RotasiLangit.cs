using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotasiLangit : MonoBehaviour
{
    public float kecepatanRotasi = 0.5f;

    void update()
    {
        transform.Rotate(Vector3.up * kecepatanRotasi * Time.deltaTime);
    }
}
