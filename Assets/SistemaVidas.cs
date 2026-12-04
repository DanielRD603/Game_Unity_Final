using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// Sistema de vidas del jugador (corazones).
// - Un enemigo quita 1 vida, empuja al jugador y lo hace invulnerable un momento (parpadea).
// - Caer al agua o al vacío quita 1 vida y lo devuelve al último checkpoint.
// - Con 0 vidas aparece la pantalla de "¡Perdiste!".
public class SistemaVidas : MonoBehaviour
{
    public int vidasMaximas = 3;
    public float tiempoInvulnerable = 1.5f;
    public Vector2 empujeDanio = new Vector2(6f, 6f);
    public float fuerzaRebote = 8f;
    [Tooltip("Al perder todas las vidas se reinicia la escena (como pide la guía). Si está apagado, sale la pantalla de ¡Perdiste!")]
    public bool reiniciarEscenaAlPerder = true;
    [Tooltip("Si el jugador baja de esta altura, se considera que cayó al vacío.")]
    public float alturaMinima = -30f;

    public static SistemaVidas Instancia { get; private set; }

    public int Vidas { get; private set; }
    public Vector3 PuntoReaparicion { get; private set; }
    public bool Invulnerable => Time.time < finInvulnerable || (poderes != null && poderes.Invencible);

    private float finInvulnerable;
    private bool reapareciendo;
    private bool derrotado;
    private PlayerController jugador;
    private PoderesJugador poderes;
    private SpriteRenderer sr;
    private Rigidbody2D rb;

    void Awake()
    {
        Instancia = this;
        Vidas = vidasMaximas;
        jugador = GetComponent<PlayerController>();
        poderes = GetComponent<PoderesJugador>();
        sr = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        PuntoReaparicion = transform.position;
    }

    void Update()
    {
        if (!reapareciendo && sr != null)
            sr.enabled = Time.time >= finInvulnerable || Mathf.Repeat(Time.time * 12f, 1f) > 0.4f;

        if (!reapareciendo && !derrotado && transform.position.y < alturaMinima)
            PerderVidaYReaparecer();
    }

    public void FijarCheckpoint(Vector3 punto)
    {
        PuntoReaparicion = punto;
    }

    public void GanarVida()
    {
        if (Vidas < vidasMaximas)
            Vidas++;
    }

    // Daño de un enemigo. Devuelve true si el jugador perdió una vida.
    public bool RecibirDanio(Vector3 origen)
    {
        if (derrotado || reapareciendo || Invulnerable)
            return false;

        Vidas--;
        Efectos.Destello(transform.position, new Color(1f, 0.3f, 0.3f), 14);
        if (CamaraSeguimiento.Instancia != null)
            CamaraSeguimiento.Instancia.Temblar(0.25f, 0.3f);

        if (Vidas <= 0)
        {
            Derrota();
            return true;
        }

        finInvulnerable = Time.time + tiempoInvulnerable;
        float lado = transform.position.x >= origen.x ? 1f : -1f;
        if (jugador != null)
            jugador.Empujar(new Vector2(lado * empujeDanio.x, empujeDanio.y), 0.3f);
        return true;
    }

    public void CaerAlAgua()
    {
        PerderVidaYReaparecer();
    }

    void PerderVidaYReaparecer()
    {
        if (derrotado || reapareciendo)
            return;

        Vidas--;
        if (Vidas <= 0)
        {
            Derrota();
            return;
        }
        StartCoroutine(Reaparecer());
    }

    IEnumerator Reaparecer()
    {
        reapareciendo = true;
        rb.linearVelocity = Vector2.zero;
        rb.simulated = false;
        sr.enabled = false;

        yield return new WaitForSeconds(0.7f);

        transform.position = PuntoReaparicion;
        rb.simulated = true;
        rb.linearVelocity = Vector2.zero;
        sr.enabled = true;
        reapareciendo = false;
        finInvulnerable = Time.time + tiempoInvulnerable;

        if (CamaraSeguimiento.Instancia != null)
            CamaraSeguimiento.Instancia.Centrar();
        Efectos.Destello(transform.position, Color.white, 12);
        HUDJuego.Mensaje("¡Otra vez!");
    }

    void Derrota()
    {
        Vidas = 0;
        derrotado = true;
        if (reiniciarEscenaAlPerder)
            StartCoroutine(ReiniciarEscena());
        else
            PantallaFinal.Mostrar("¡Perdiste!");
    }

    // Los enemigos te tocaron hasta quitarte todas las vidas: se reinicia la escena.
    IEnumerator ReiniciarEscena()
    {
        HUDJuego.Mensaje("¡Perdiste! Reiniciando...");
        rb.linearVelocity = Vector2.zero;
        rb.simulated = false;
        if (jugador != null) jugador.enabled = false;
        yield return new WaitForSecondsRealtime(1.5f);
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // Lo llaman los enemigos cuando tocan al jugador.
    // Si el jugador cae encima del enemigo (o es invencible), el enemigo muere.
    // Devuelve true si el enemigo fue derrotado.
    public static bool ContactoConEnemigo(GameObject enemigo, Collision2D colision)
    {
        SistemaVidas vidas = colision.gameObject.GetComponent<SistemaVidas>();
        if (vidas == null)
        {
            // Sin sistema de vidas: se reinicia la escena directamente
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            return false;
        }

        AnimacionEnemigo anim = enemigo.GetComponent<AnimacionEnemigo>();
        if (anim != null && anim.Muerto)
            return false;

        bool desdeArriba = colision.collider.bounds.min.y > colision.otherCollider.bounds.center.y;
        bool invencible = vidas.poderes != null && vidas.poderes.Invencible;

        if (desdeArriba || invencible)
        {
            if (anim != null) anim.Morir();
            else Destroy(enemigo);

            if (desdeArriba && vidas.jugador != null)
                vidas.jugador.Rebotar(vidas.fuerzaRebote);
            return true;
        }

        vidas.RecibirDanio(enemigo.transform.position);
        return false;
    }
}
