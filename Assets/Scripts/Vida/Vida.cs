using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Vida : MonoBehaviour
{
    public Image rellenoVida;
    private MovimientoJugador jugador;
    private float vidaMax;


    void Start()
    {
        jugador = GameObject.Find("Juanjo").GetComponent<MovimientoJugador>();
        vidaMax = jugador.vidaMax;
    }

    void Update()
    {
        rellenoVida.fillAmount = jugador.vidaRestante / vidaMax;
    }
}
