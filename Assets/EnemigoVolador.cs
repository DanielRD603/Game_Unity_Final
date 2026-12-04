using UnityEngine;


[RequireComponent(typeof(Rigidbody2D))]
public class EnemigoVolador : MonoBehaviour
{
    [Tooltip("Distancia que recorre a cada lado de su posición inicial.")]
    public float distancia = 3f;
    public float velocidad = 2f;
    [Tooltip("Altura de las ondas que hace al volar.")]
    public float amplitud = 0.6f;
    public float frecuencia = 2.5f;

    private Rigidbody2D rb;
    private Vector2 inicio;
    private Vector3 escala;
    private float t;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        inicio = rb.position;
        escala = transform.localScale;
        t = Random.value * 10f;
    }

    void FixedUpdate()
    {
        t += Time.fixedDeltaTime;
        float x = Mathf.Sin(t * velocidad / Mathf.Max(0.1f, distancia)) * distancia;
        float y = Mathf.Sin(t * frecuencia) * amplitud;
        Vector2 destino = inicio + new Vector2(x, y);

        float dir = destino.x - rb.position.x;
        if (Mathf.Abs(dir) > 0.001f)
         
            transform.localScale = new Vector3(Mathf.Abs(escala.x) * (dir > 0 ? -1f : 1f), escala.y, escala.z);

        rb.MovePosition(destino);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
            SistemaVidas.ContactoConEnemigo(gameObject, collision);
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
            SistemaVidas.ContactoConEnemigo(gameObject, collision);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector3 p = Application.isPlaying ? (Vector3)inicio : transform.position;
        Gizmos.DrawLine(p + Vector3.left * distancia, p + Vector3.right * distancia);
    }
}
