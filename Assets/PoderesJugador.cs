using UnityEngine;

public enum TipoPoder { Ninguno, DobleSalto, Velocidad, Invencible }


public class PoderesJugador : MonoBehaviour
{
    public float duracion = 10f;
    public float multiplicadorVelocidad = 1.6f;

    public TipoPoder Activo { get; private set; } = TipoPoder.Ninguno;
    public float Duracion => duracion;
    public float TiempoRestante => Activo == TipoPoder.Ninguno ? 0f : Mathf.Max(0f, fin - Time.time);

    public bool DobleSalto => Activo == TipoPoder.DobleSalto;
    public bool Velocidad => Activo == TipoPoder.Velocidad;
    public bool Invencible => Activo == TipoPoder.Invencible;
    public float MultiplicadorVelocidad => Velocidad ? multiplicadorVelocidad : 1f;

    private float fin;
    private float proximaEstela;
    private SpriteRenderer sr;
    private Color colorBase = Color.white;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        if (sr != null)
            colorBase = sr.color;
    }

    public void Activar(TipoPoder tipo)
    {
        Activo = tipo;
        fin = Time.time + duracion;
    }

    void Update()
    {
        if (Activo == TipoPoder.Ninguno || sr == null)
            return;

        if (Time.time >= fin)
        {
            Activo = TipoPoder.Ninguno;
            sr.color = colorBase;
            HUDJuego.Mensaje("Se acabó el poder");
            return;
        }

        Color tinte = colorBase;
        switch (Activo)
        {
            case TipoPoder.DobleSalto:
                tinte = new Color(0.7f, 0.88f, 1f);
                break;
            case TipoPoder.Velocidad:
                tinte = new Color(1f, 0.95f, 0.6f);
                if (Time.time >= proximaEstela && Mathf.Abs(GetComponent<Rigidbody2D>().linearVelocity.x) > 0.5f)
                {
                    proximaEstela = Time.time + 0.05f;
                    Efectos.Estela(sr, new Color(1f, 0.9f, 0.3f, 0.5f));
                }
                break;
            case TipoPoder.Invencible:
                tinte = Color.HSVToRGB(Mathf.Repeat(Time.time * 1.5f, 1f), 0.45f, 1f);
                break;
        }

        bool avisar = TiempoRestante < 2f && Mathf.Repeat(Time.time * 6f, 1f) > 0.5f;
        sr.color = avisar ? colorBase : tinte;
    }
}
