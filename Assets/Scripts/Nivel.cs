using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Nivel : MonoBehaviour
{
    public Transform destinoJugador;      // InicioNivel2. En la meta de victoria se deja vacio
    public bool congelarJugador = false;  // true en victoria/derrota: el jugador ya no se mueve
    public GameObject fondoQuitar;        // el fondo que se desactiva
    public GameObject fondoPoner;         // el fondo que se activa (en la meta 2 el de victoria)

    bool usada;

    void OnTriggerEnter2D(Collider2D other)
    {
        MovimientoJugador jugador = other.GetComponentInParent<MovimientoJugador>();
        if (jugador != null) Activar(jugador);
    }

    public void Activar(MovimientoJugador jugador)
    {
        Debug.Log("Meta tocada: " + gameObject.name);
        if (usada) return;
        usada = true;

        Rigidbody2D rb = jugador.GetComponent<Rigidbody2D>();
        if (rb != null) rb.velocity = Vector2.zero;

        // 1. Llevar al jugador (solo si hay destino)
        if (destinoJugador != null)
        {
            jugador.transform.position = new Vector3(
                destinoJugador.position.x, destinoJugador.position.y, jugador.transform.position.z);
        }

        // 2. Cambiar de fondo
        if (fondoQuitar != null) fondoQuitar.SetActive(false);
        if (fondoPoner != null) fondoPoner.SetActive(true);

        // 3. En victoria/derrota, dejar al jugador quieto
        if (congelarJugador)
        {
            jugador.enabled = false;
            Animator a = jugador.GetComponent<Animator>();
            if (a != null) a.SetBool("Moviendo", false);
            if (rb != null) rb.simulated = false;
        }
    }
}