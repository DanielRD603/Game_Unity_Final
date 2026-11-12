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

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.freezeRotation = true;
        if (animator == null)
            animator = GetComponent<Animator>();
    }

    void Update()
    {
        
        entradaX = Input.GetAxis("Horizontal");

       
        animator.SetFloat("movement", entradaX);

        if (entradaX > 0)
            transform.localScale = new Vector3(1f, 1f, 1f);
        else if (entradaX < 0)
            transform.localScale = new Vector3(-1f, 1f, 1f);

        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, LongitudRaycast, CapaSuelo);
        enSuelo = hit.collider != null;

        if (Input.GetKeyDown(KeyCode.Space) && enSuelo)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
            rb.AddForce(new Vector2(0f, FuerzaSalto), ForceMode2D.Impulse);
        }
        animator.SetBool("Ensuelo", enSuelo);
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(entradaX * speed, rb.linearVelocity.y);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Collectible"))
        {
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
