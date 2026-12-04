using UnityEngine;


public class ParticulaSimple : MonoBehaviour
{
    public Vector2 velocidad;
    public float vida = 0.5f;
    public float gravedad = 6f;
    public bool encoger = true;

    private float t;
    private SpriteRenderer sr;
    private Color colorInicial;
    private Vector3 escalaInicial;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        colorInicial = sr.color;
        escalaInicial = transform.localScale;
    }

    void Update()
    {
        t += Time.deltaTime;
        velocidad.y -= gravedad * Time.deltaTime;
        transform.position += (Vector3)(velocidad * Time.deltaTime);

        float k = Mathf.Clamp01(t / vida);
        Color c = colorInicial;
        c.a = colorInicial.a * (1f - k);
        sr.color = c;
        if (encoger)
            transform.localScale = escalaInicial * (1f - k * 0.7f);

        if (t >= vida)
            Destroy(gameObject);
    }
}
