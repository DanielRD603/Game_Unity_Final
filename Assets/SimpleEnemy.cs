using UnityEngine;
using UnityEngine.SceneManagement;

public class SimpleEnemy : MonoBehaviour
{
    public float velocidad = 5f;
    public float distanciaPatrulla = 6f;

    private Rigidbody2D rb;
    private Vector3 posicionInicial;
    private int direccion = 1;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.freezeRotation = true;
        posicionInicial = transform.position;
    }

    void FixedUpdate()
    {
        float recorrido = transform.position.x - posicionInicial.x;

        if (recorrido >= distanciaPatrulla)
            direccion = -1;
        else if (recorrido <= -distanciaPatrulla)
            direccion = 1;

        rb.linearVelocity = new Vector2(direccion * velocidad, rb.linearVelocity.y);
        transform.localScale = new Vector3(direccion, 1f, 1f);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
