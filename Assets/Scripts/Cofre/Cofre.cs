using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cofre : MonoBehaviour
{
    public bool curaVida;        //  true -> rellena toda la vida. false -> sube el danno

    Animator anim;
    bool abierto;

    void Start()
    {
        anim = GetComponent<Animator>();
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (abierto) return;

        MovimientoJugador jugador = collision.GetComponentInParent<MovimientoJugador>();
        if (jugador != null)
        {
            abierto = true;
            anim.SetTrigger("Abrir");

            if (curaVida)
            {
                jugador.CurarTodo();
            }
            else
            {
                jugador.MasDanno(2);
            }
        }
    }
}