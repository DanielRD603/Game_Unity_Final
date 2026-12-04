using UnityEngine;
using UnityEngine.Tilemaps;


[DefaultExecutionOrder(50)]
[RequireComponent(typeof(Camera))]
public class CamaraSeguimiento : MonoBehaviour
{
    [Tooltip("A quién sigue la cámara. Si está vacío busca el objeto con tag Player.")]
    public Transform objetivo;

    [Tooltip("Desplazamiento respecto al jugador (por ejemplo, un poco hacia arriba).")]
    public Vector2 desplazamiento = new Vector2(0f, 1.5f);

    [Tooltip("Tiempo de suavizado. 0 = pegada al jugador, más alto = más suave.")]
    public float suavizado = 0.15f;

    [Tooltip("Cuánto se adelanta la cámara hacia donde mira el jugador.")]
    public float adelanto = 2f;

    [Tooltip("Tilemap del nivel. La cámara no mostrará nada fuera de sus bordes.")]
    public Tilemap limites;

    public static CamaraSeguimiento Instancia { get; private set; }

    private Camera cam;
    private Vector3 velocidad;
    private Vector3 posicionSuave;
    private float adelantoActual;
    private float intensidadTemblor;
    private float finTemblor;

    void Awake()
    {
        Instancia = this;
    }

    void Start()
    {
        cam = GetComponent<Camera>();

        if (objetivo == null)
        {
            GameObject jugador = GameObject.FindGameObjectWithTag("Player");
            if (jugador != null)
                objetivo = jugador.transform;
        }

        posicionSuave = transform.position;
        Centrar();
    }

    public void Centrar()
    {
        if (objetivo == null)
            return;
        posicionSuave = Limitar(PosicionDeseada());
        velocidad = Vector3.zero;
        transform.position = posicionSuave;
    }

    public void Temblar(float intensidad, float duracion)
    {
        intensidadTemblor = intensidad;
        finTemblor = Time.time + duracion;
    }

    void LateUpdate()
    {
        if (objetivo == null)
            return;

        
        float mirada = Mathf.Sign(objetivo.localScale.x);
        adelantoActual = Mathf.Lerp(adelantoActual, mirada * adelanto, 3f * Time.deltaTime);

        Vector3 destino = Limitar(PosicionDeseada());
        posicionSuave = Vector3.SmoothDamp(posicionSuave, destino, ref velocidad, suavizado);

        Vector3 temblor = Vector3.zero;
        if (Time.time < finTemblor && Time.timeScale > 0f)
            temblor = (Vector3)(Random.insideUnitCircle * intensidadTemblor);

        transform.position = posicionSuave + temblor;
    }

    Vector3 PosicionDeseada()
    {
        return new Vector3(
            objetivo.position.x + desplazamiento.x + adelantoActual,
            objetivo.position.y + desplazamiento.y,
            transform.position.z);
    }

    Vector3 Limitar(Vector3 posicion)
    {
        if (limites == null || cam == null)
            return posicion;

        Vector3 min = limites.CellToWorld(limites.cellBounds.min);
        Vector3 max = limites.CellToWorld(limites.cellBounds.max);

        float medioAlto = cam.orthographicSize;
        float medioAncho = medioAlto * cam.aspect;

        posicion.x = LimitarEje(posicion.x, min.x + medioAncho, max.x - medioAncho);
        posicion.y = LimitarEje(posicion.y, min.y + medioAlto, max.y - medioAlto);
        return posicion;
    }

 
    static float LimitarEje(float valor, float minimo, float maximo)
    {
        if (minimo > maximo)
            return (minimo + maximo) * 0.5f;
        return Mathf.Clamp(valor, minimo, maximo);
    }
}
