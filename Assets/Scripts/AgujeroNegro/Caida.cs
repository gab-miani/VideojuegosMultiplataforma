using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Caida : MonoBehaviour
{

    public Transform puntoReaparicion;   // si se deja vacio vuelve 
    public int danno = 1;

    void OnTriggerEnter2D(Collider2D collision)
    {
        MovimientoJugador jugador = collision.GetComponentInParent<MovimientoJugador>();
        if (jugador != null)
        {
            jugador.CaeAlVacio(danno, puntoReaparicion);
        }
    }
}