using UnityEngine;


public class EfectosAmbientales : MonoBehaviour
{
    public Sprite luciernaga;
    public Sprite[] hojas;
    public Sprite rayoDeLuz;
    public int cantidadLuciernagas = 28;
    public int cantidadHojas = 14;
    public int cantidadRayos = 5;

    private Transform cam;
    private Camera camara;

    private Transform[] luces;
    private SpriteRenderer[] lucesSr;
    private Vector2[] lucesSemilla;

    private Transform[] hojasT;
    private float[] hojasVel;
    private float[] hojasFase;

    private Transform[] rayos;
    private SpriteRenderer[] rayosSr;
    private float[] rayosX;

    void Start()
    {
        camara = Camera.main;
        if (camara == null) { enabled = false; return; }
        cam = camara.transform;
        Vector2 vista = TamanoVista();

        luces = new Transform[cantidadLuciernagas];
        lucesSr = new SpriteRenderer[cantidadLuciernagas];
        lucesSemilla = new Vector2[cantidadLuciernagas];
        for (int i = 0; i < cantidadLuciernagas; i++)
        {
            lucesSr[i] = Crear("Luciernaga", luciernaga, 15, 1f);
            luces[i] = lucesSr[i].transform;
            luces[i].position = PuntoAleatorio(vista);
            lucesSemilla[i] = new Vector2(Random.value * 100f, Random.value * 100f);
        }

        hojasT = new Transform[cantidadHojas];
        hojasVel = new float[cantidadHojas];
        hojasFase = new float[cantidadHojas];
        for (int i = 0; i < cantidadHojas; i++)
        {
            Sprite s = hojas != null && hojas.Length > 0 ? hojas[i % hojas.Length] : null;
            hojasT[i] = Crear("Hoja", s, 14, 1f).transform;
            hojasT[i].position = PuntoAleatorio(vista);
            hojasVel[i] = Random.Range(0.6f, 1.3f);
            hojasFase[i] = Random.value * 10f;
        }

        rayos = new Transform[cantidadRayos];
        rayosSr = new SpriteRenderer[cantidadRayos];
        rayosX = new float[cantidadRayos];
        for (int i = 0; i < cantidadRayos; i++)
        {
            rayosSr[i] = Crear("RayoDeLuz", rayoDeLuz, -90, 1f);
            rayos[i] = rayosSr[i].transform;
            rayos[i].localScale = new Vector3(Random.Range(2.5f, 4f), 3.2f, 1f);
            rayos[i].rotation = Quaternion.Euler(0f, 0f, -22f);
            rayosX[i] = (i + Random.Range(-0.3f, 0.3f)) * vista.x * 1.6f / cantidadRayos;
        }
    }

    SpriteRenderer Crear(string nombre, Sprite sprite, int orden, float escala)
    {
        GameObject go = new GameObject(nombre);
        go.transform.SetParent(transform, false);
        go.transform.localScale = Vector3.one * escala;
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = orden;
        return sr;
    }

    Vector2 TamanoVista()
    {
        float alto = camara.orthographicSize * 2f;
        return new Vector2(alto * camara.aspect, alto);
    }

    Vector3 PuntoAleatorio(Vector2 vista)
    {
        return new Vector3(cam.position.x + Random.Range(-0.5f, 0.5f) * vista.x,
                           cam.position.y + Random.Range(-0.5f, 0.5f) * vista.y, 0f);
    }

 
    void Envolver(Transform t, Vector2 vista)
    {
        Vector3 p = t.position;
        float mx = vista.x * 0.5f + 1f, my = vista.y * 0.5f + 1f;
        if (p.x < cam.position.x - mx) p.x += mx * 2f;
        if (p.x > cam.position.x + mx) p.x -= mx * 2f;
        if (p.y < cam.position.y - my) p.y += my * 2f;
        if (p.y > cam.position.y + my) p.y -= my * 2f;
        t.position = p;
    }

    void Update()
    {
        Vector2 vista = TamanoVista();
        float tiempo = Time.time;

      
        for (int i = 0; i < luces.Length; i++)
        {
            Vector2 s = lucesSemilla[i];
            Vector3 mov = new Vector3(Mathf.PerlinNoise(s.x, tiempo * 0.3f) - 0.5f,
                                      Mathf.PerlinNoise(s.y, tiempo * 0.3f) - 0.5f, 0f);
            luces[i].position += mov * 1.6f * Time.deltaTime;
            Envolver(luces[i], vista);
            float brillo = 0.35f + 0.65f * Mathf.Abs(Mathf.Sin(tiempo * 1.5f + s.x));
            lucesSr[i].color = new Color(1f, 1f, 0.75f, brillo);
            luces[i].localScale = Vector3.one * (0.7f + 0.4f * brillo);
        }

     
        for (int i = 0; i < hojasT.Length; i++)
        {
            float f = hojasFase[i];
            Vector3 p = hojasT[i].position;
            p.y -= hojasVel[i] * Time.deltaTime;
            p.x += Mathf.Sin(tiempo * 1.7f + f) * 1.2f * Time.deltaTime;
            hojasT[i].position = p;
            hojasT[i].rotation = Quaternion.Euler(0f, 0f, Mathf.Sin(tiempo * 2f + f) * 50f);
            Envolver(hojasT[i], vista);
        }

      
        float ancho = vista.x * 1.6f;
        for (int i = 0; i < rayos.Length; i++)
        {
            float rel = Mathf.Repeat(rayosX[i] - cam.position.x * 0.3f + ancho * 0.5f, ancho) - ancho * 0.5f;
            rayos[i].position = new Vector3(cam.position.x + rel, cam.position.y + vista.y * 0.15f, 0f);
            rayosSr[i].color = new Color(1f, 1f, 0.9f, 0.55f + 0.35f * Mathf.Sin(tiempo * 0.7f + i * 1.3f));
        }
    }
}
