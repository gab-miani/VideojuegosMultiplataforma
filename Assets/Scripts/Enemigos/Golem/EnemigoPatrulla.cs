using UnityEngine;

public class EnemigoPatrulla : MonoBehaviour, IGolpeable
{
    public Transform puntoA;               
    public Transform puntoB;
    public float velocidad;
    public float tiempoEspera;             
    public Vector2 tamannoAtaque;
    public float distanciaAtaque;
    public LayerMask capaJugador;
    public int vidaMax;

    const float TOL = 0.1f;
    Transform destino;
    int direccion;
    float espera;
    bool atacando;
    bool muerto;
    int vida;
    GameObject aGolpear;
    Animator anim;
    SpriteRenderer sprite;
    Rigidbody2D cuerpo;

    void Start()
    {
        anim = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();
        cuerpo = GetComponent<Rigidbody2D>();
        vida = vidaMax;
        direccion = 1;
        destino = puntoB;
    }

    void Update()
    {
        if (muerto) return;

        atacando = DetectarJugador();
        if (!atacando)
        {
            ActualizarPunto();
        }
        Girar();

        anim.SetBool("Atacar", atacando);
        anim.SetBool("Andando", !atacando && espera <= 0);
    }

    void FixedUpdate()
    {
        if (muerto || atacando || espera > 0)
        {
            cuerpo.velocity = new Vector2(0, cuerpo.velocity.y);
        }
        else
        {
            cuerpo.velocity = new Vector2(direccion * velocidad, cuerpo.velocity.y);
        }
    }

    // si llega al punto cambia al otro (solo mira la x)
    void ActualizarPunto()
    {
        if (espera > 0)
        {
            espera -= Time.deltaTime;
            return;
        }

        float dx = destino.position.x - transform.position.x;
        if (Mathf.Abs(dx) < TOL)
        {
            if (destino == puntoA)
            {
                destino = puntoB;
            }
            else
            {
                destino = puntoA;
            }
            espera = tiempoEspera;
        }
        else if (dx > 0)
        {
            direccion = 1;
        }
        else
        {
            direccion = -1;
        }
    }

    void Girar()
    {
        if (direccion >= 0)
        {
            sprite.flipX = false;
        }
        else
        {
            sprite.flipX = true;
        }
    }

    bool DetectarJugador()
    {
        RaycastHit2D rayo = Physics2D.BoxCast(
            transform.position, tamannoAtaque, 0,
            Vector2.right * direccion, distanciaAtaque, capaJugador);

        if (rayo)
        {
            aGolpear = rayo.rigidbody.gameObject;
            return true;
        }
        else
        {
            aGolpear = null;
            return false;
        }
    }

    // evento de animacion en el frame del golpe de Ataca
    public void Golpear()
    {
        Debug.Log("Golpear, aGolpear = " + aGolpear);
        if (muerto) return;
        if (aGolpear != null)
        {
            aGolpear.GetComponent<MovimientoJugador>().RecibeDanno(1, transform.position);
        }
    }

    public void RecibeGolpe(int danno)
    {
        if (muerto) return;

        vida -= danno;
        if (vida <= 0)
        {
            muerto = true;
            anim.SetBool("Atacar", false);
            anim.SetBool("Andando", false);
            anim.SetTrigger("Muerte");
        }
        else
        {
            anim.SetTrigger("Herido");
        }
    }

    // evento de animacion al final de Muere
    public void Desaparecer()
    {
        Destroy(gameObject);
    }

    void OnDrawGizmos()
    {
        Gizmos.DrawWireCube(
            transform.position + Vector3.right * (direccion == 0 ? 1 : direccion) * distanciaAtaque,
            tamannoAtaque);
    }
}