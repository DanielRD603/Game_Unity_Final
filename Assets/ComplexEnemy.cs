using UnityEngine;
using UnityEngine.SceneManagement;

public class ComplexEnemy : MonoBehaviour
{
    public float velocidad = 2f;
    public float velocidadPersecucion = 3.5f;
    public float rangoDeteccion = 5f;
    public float FuerzaSalto = 7f;
    public float LongitudRaycast = 0.6f;
    public LayerMask CapaSuelo;

    private Rigidbody2D rb;
    private Transform jugador;
    private int direccion = 1;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.freezeRotation = true;

        GameObject objJugador = GameObject.FindGameObjectWithTag("Player");
        if (objJugador != null)
            jugador = objJugador.transform;
    }

    void FixedUpdate()
    {
        Vector2 posicion = transform.position;
        bool enSuelo = Physics2D.Raycast(posicion, Vector2.down, LongitudRaycast, CapaSuelo);

        bool persiguiendo = jugador != null
            && Vector2.Distance(posicion, jugador.position) <= rangoDeteccion;

        if (persiguiendo)
            direccion = jugador.position.x > posicion.x ? 1 : -1;

        
        Vector2 frente = posicion + new Vector2(direccion * 0.5f, 0f);
        bool haySueloDelante = Physics2D.Raycast(frente, Vector2.down, LongitudRaycast + 0.5f, CapaSuelo);
        bool hayPared = Physics2D.Raycast(posicion, Vector2.right * direccion, 0.6f, CapaSuelo);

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
        transform.localScale = new Vector3(direccion, 1f, 1f);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, rangoDeteccion);
    }
}