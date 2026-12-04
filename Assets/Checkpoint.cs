using UnityEngine;

// Punto de control (bandera). Al tocarla, la bandera se levanta
// y el jugador reaparecerá aquí si cae al agua o al vacío.
[RequireComponent(typeof(Collider2D))]
public class Checkpoint : MonoBehaviour
{
    public Sprite banderaApagada;
    public Sprite[] banderaActiva;
    public float cuadrosPorSegundo = 6f;

    private SpriteRenderer sr;
    private bool activo;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        GetComponent<Collider2D>().isTrigger = true;
        if (banderaApagada != null)
            sr.sprite = banderaApagada;
    }

    void Update()
    {
        if (activo && banderaActiva != null && banderaActiva.Length > 0)
            sr.sprite = banderaActiva[(int)(Time.time * cuadrosPorSegundo) % banderaActiva.Length];
    }

    void OnTriggerEnter2D(Collider2D otro)
    {
        if (activo || !otro.CompareTag("Player"))
            return;

        SistemaVidas vidas = otro.GetComponent<SistemaVidas>();
        if (vidas == null)
            return;

        activo = true;
        vidas.FijarCheckpoint(transform.position);
        Efectos.Destello(transform.position + Vector3.up * 0.5f, new Color(1f, 0.85f, 0.3f), 18);
        HUDJuego.Mensaje("¡Punto de control!");
    }
}
