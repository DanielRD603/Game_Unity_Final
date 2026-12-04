using UnityEngine;

public class ComplexEnemy : MonoBehaviour
{
    public float velocidad = 2f;
    public float velocidadPersecucion = 3.5f;
    public float rangoDeteccion = 5f;
    public float FuerzaSalto = 7f;
    public float LongitudRaycast = 0.1f;
    public LayerMask CapaSuelo;

    private Rigidbody2D rb;
    private Collider2D col;
    private bool persiguiendo;
    private Transform jugador;
    private int direccion = 1;
    private Vector3 escalaInicial;
    private AnimacionEnemigo anim;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.freezeRotation = true;
        col = GetComponent<Collider2D>();
        escalaInicial = transform.localScale;
        anim = GetComponent<AnimacionEnemigo>();

        GameObject objJugador = GameObject.FindGameObjectWithTag("Player");
        if (objJugador != null)
            jugador = objJugador.transform;
    }

    void FixedUpdate()
    {
        
        Bounds limites = col.bounds;
        Vector2 posicion = limites.center;
        float medioAncho = limites.extents.x;
        float medioAlto = limites.extents.y;

        bool enSuelo = Physics2D.Raycast(posicion, Vector2.down, medioAlto + LongitudRaycast, CapaSuelo);

        persiguiendo = jugador != null
            && Vector2.Distance(posicion, jugador.position) <= rangoDeteccion;

        if (persiguiendo)
            direccion = jugador.position.x > posicion.x ? 1 : -1;

        
        if (anim != null)
            anim.Enojado = persiguiendo;

        Vector2 frente = posicion + new Vector2(direccion * (medioAncho + 0.1f), 0f);
        bool haySueloDelante = Physics2D.Raycast(frente, Vector2.down, medioAlto + LongitudRaycast + 0.5f, CapaSuelo);
        bool hayPared = Physics2D.Raycast(posicion, Vector2.right * direccion, medioAncho + 0.1f, CapaSuelo);

        if (enSuelo && hayPared)
        {
            if (persiguiendo)
                rb.AddForce(new Vector2(0f, FuerzaSalto), ForceMode2D.Impulse);
            else
                direccion = -direccion;
        }
        else if (enSuelo && !haySueloDelante && !persiguiendo)
        {
            direccion = -direccion;
        }

        float vel = persiguiendo ? velocidadPersecucion : velocidad;
        if (enSuelo && !haySueloDelante && persiguiendo)
            vel = 0f; 

        rb.linearVelocity = new Vector2(direccion * vel, rb.linearVelocity.y);
        transform.localScale = new Vector3(Mathf.Abs(escalaInicial.x) * direccion, escalaInicial.y, escalaInicial.z);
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
        if (persiguiendo)
            return;

        foreach (ContactPoint2D contacto in collision.contacts)
        {
            if (Mathf.Abs(contacto.normal.x) > 0.5f && Mathf.Sign(contacto.normal.x) == -direccion)
            {
                direccion = -direccion;
                return;
            }
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, rangoDeteccion);
    }
}