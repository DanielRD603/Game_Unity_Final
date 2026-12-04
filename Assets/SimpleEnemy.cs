using UnityEngine;

public class SimpleEnemy : MonoBehaviour
{
    public float velocidad = 5f;
    public float distanciaPatrulla = 6f;

    [Header("Movimiento más vivo")]
    [Tooltip("Segundos que se queda quieto al darse la vuelta.")]
    public float pausaAlGirar = 0.6f;
    [Tooltip("Fuerza de los saltitos que da de vez en cuando (0 = no salta).")]
    public float fuerzaSaltito = 4f;
    public Vector2 tiempoEntreSaltitos = new Vector2(2.5f, 5f);

    private Rigidbody2D rb;
    private Vector3 posicionInicial;
    private int direccion = 1;
    private Vector3 escalaInicial;
    private float esperarHasta;
    private float proximoSaltito;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.freezeRotation = true;
        escalaInicial = transform.localScale;
        posicionInicial = transform.position;
        proximoSaltito = Time.time + Random.Range(tiempoEntreSaltitos.x, tiempoEntreSaltitos.y);
    }

    void FixedUpdate()
    {
        float recorrido = transform.position.x - posicionInicial.x;

        if (recorrido >= distanciaPatrulla && direccion == 1)
            Girar(-1);
        else if (recorrido <= -distanciaPatrulla && direccion == -1)
            Girar(1);

        float vel = Time.time < esperarHasta ? 0f : velocidad;
        rb.linearVelocity = new Vector2(direccion * vel, rb.linearVelocity.y);
        transform.localScale = new Vector3(Mathf.Abs(escalaInicial.x) * direccion, escalaInicial.y, escalaInicial.z);

  
        if (fuerzaSaltito > 0f && Time.time >= proximoSaltito && Mathf.Abs(rb.linearVelocity.y) < 0.01f)
        {
            rb.AddForce(Vector2.up * fuerzaSaltito, ForceMode2D.Impulse);
            proximoSaltito = Time.time + Random.Range(tiempoEntreSaltitos.x, tiempoEntreSaltitos.y);
        }
    }

    void Girar(int nuevaDireccion)
    {
        direccion = nuevaDireccion;
        esperarHasta = Time.time + pausaAlGirar;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
            SistemaVidas.ContactoConEnemigo(gameObject, collision);
        else
            GirarSiChocaDeLado(collision);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
            SistemaVidas.ContactoConEnemigo(gameObject, collision);
        else
            GirarSiChocaDeLado(collision);
    }

    void GirarSiChocaDeLado(Collision2D collision)
    {
        if (Time.time < esperarHasta)
            return;

        foreach (ContactPoint2D contacto in collision.contacts)
        {
            if (Mathf.Abs(contacto.normal.x) > 0.5f && Mathf.Sign(contacto.normal.x) == -direccion)
            {
                Girar(-direccion);
                return;
            }
        }
    }
}
