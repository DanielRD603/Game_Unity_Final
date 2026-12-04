using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public Animator animator;
    public float speed = 5f;
    public float FuerzaSalto = 10f;
    public float LongitudRaycast = 0.1f;
    public LayerMask CapaSuelo;

    [SerializeField] private ContadorJuego contadorJuego;

    private bool enSuelo;
    private float entradaX;
    private Rigidbody2D rb;
    private Vector3 escalaInicial;

    private PoderesJugador poderes;
    private int saltosEnElAire;
    private float tiempoSinControl;

    public bool EnSuelo => enSuelo;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.freezeRotation = true;
        escalaInicial = transform.localScale;
        poderes = GetComponent<PoderesJugador>();
        if (animator == null)
            animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (Time.timeScale == 0f)
            return;

        entradaX = Input.GetAxis("Horizontal");

        animator.SetFloat("movement", entradaX);

        if (entradaX > 0)
            transform.localScale = new Vector3(Mathf.Abs(escalaInicial.x), escalaInicial.y, escalaInicial.z);
        else if (entradaX < 0)
            transform.localScale = new Vector3(-Mathf.Abs(escalaInicial.x), escalaInicial.y, escalaInicial.z);

        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, LongitudRaycast, CapaSuelo);
        enSuelo = hit.collider != null;
        if (enSuelo)
            saltosEnElAire = 0;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (enSuelo)
            {
                Saltar(1f);
            }
            else if (poderes != null && poderes.DobleSalto && saltosEnElAire < 1)
            {
                saltosEnElAire++;
                Saltar(0.9f);
                Efectos.Destello(transform.position, new Color(0.5f, 0.85f, 1f), 8);
            }
        }
        animator.SetBool("Ensuelo", enSuelo);
    }

    void FixedUpdate()
    {
        if (tiempoSinControl > 0f)
        {
            tiempoSinControl -= Time.fixedDeltaTime;
            return;
        }

        float velocidad = speed * (poderes != null ? poderes.MultiplicadorVelocidad : 1f);
        rb.linearVelocity = new Vector2(entradaX * velocidad, rb.linearVelocity.y);
    }

    public void Saltar(float factor)
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
        rb.AddForce(new Vector2(0f, FuerzaSalto * factor), ForceMode2D.Impulse);
    }

    public void Rebotar(float fuerza)
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, fuerza);
        saltosEnElAire = 0;
    }

    public void Empujar(Vector2 velocidad, float duracion)
    {
        rb.linearVelocity = velocidad;
        tiempoSinControl = duracion;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Collectible"))
        {
            Efectos.Destello(other.transform.position, new Color(1f, 0.9f, 0.3f), 12);
            contadorJuego.Sumar(other.name);
            Destroy(other.gameObject);
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, transform.position + Vector3.down * LongitudRaycast);
    }
}
