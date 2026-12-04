using UnityEngine;

public enum TipoObjetoPoder { DobleSalto, Velocidad, Invencible, VidaExtra }


[RequireComponent(typeof(Collider2D))]
public class PoderEspecial : MonoBehaviour
{
    public TipoObjetoPoder tipo;
    [Tooltip("Segundos para volver a aparecer. 0 = no vuelve.")]
    public float reaparecerEn = 15f;

    private SpriteRenderer sr;
    private Collider2D col;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
        col.isTrigger = true;
    }

    void OnTriggerEnter2D(Collider2D otro)
    {
        if (!otro.CompareTag("Player"))
            return;

        Color color = Color.white;
        if (tipo == TipoObjetoPoder.VidaExtra)
        {
            SistemaVidas vidas = otro.GetComponent<SistemaVidas>();
            if (vidas == null || vidas.Vidas >= vidas.vidasMaximas)
                return; // con las vidas llenas no se recoge
            vidas.GanarVida();
            HUDJuego.Mensaje("¡Vida extra!");
            color = new Color(1f, 0.3f, 0.35f);
        }
        else
        {
            PoderesJugador poderes = otro.GetComponent<PoderesJugador>();
            if (poderes == null)
                return;
            switch (tipo)
            {
                case TipoObjetoPoder.DobleSalto:
                    poderes.Activar(TipoPoder.DobleSalto);
                    HUDJuego.Mensaje("¡Doble salto!");
                    color = new Color(0.4f, 0.75f, 1f);
                    break;
                case TipoObjetoPoder.Velocidad:
                    poderes.Activar(TipoPoder.Velocidad);
                    HUDJuego.Mensaje("¡Súper velocidad!");
                    color = new Color(1f, 0.85f, 0.2f);
                    break;
                case TipoObjetoPoder.Invencible:
                    poderes.Activar(TipoPoder.Invencible);
                    HUDJuego.Mensaje("¡Invencible!");
                    color = new Color(1f, 0.95f, 0.4f);
                    break;
            }
        }

        Efectos.Destello(transform.position, color, 16);

        if (reaparecerEn > 0f && tipo != TipoObjetoPoder.VidaExtra)
        {
            Mostrar(false);
            Invoke(nameof(Reaparecer), reaparecerEn);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Reaparecer()
    {
        Mostrar(true);
        Efectos.Destello(transform.position, Color.white, 8);
    }

    void Mostrar(bool visible)
    {
        if (sr != null) sr.enabled = visible;
        col.enabled = visible;
    }
}
