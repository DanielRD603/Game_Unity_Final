using System.Collections;
using UnityEngine;

// Da vida a los enemigos: animación cuadro a cuadro, rebote y estiramiento al caminar,
// respiración cuando están quietos, color de enojo y muerte aplastada.
// El dibujo está en un hijo ("Visual") para no chocar con el volteo que hacen los scripts de movimiento.
public class AnimacionEnemigo : MonoBehaviour
{
    public SpriteRenderer visual;
    public Sprite[] cuadros;
    public float cuadrosPorSegundoCaminando = 8f;
    public float cuadrosPorSegundoQuieto = 3f;
    [Tooltip("Cuánto salta el dibujo en cada paso.")]
    public float rebote = 0.08f;
    [Tooltip("Cuánto se aplasta y estira al moverse.")]
    public float estiramiento = 0.08f;
    public Color colorEnojado = new Color(1f, 0.45f, 0.45f);

    public bool Enojado { get; set; }
    public bool Muerto { get; private set; }

    private Rigidbody2D rb;
    private Animator animador;   // si el dibujo tiene Animator, él cambia los cuadros
    private Vector3 escalaVisual;
    private Vector3 posicionVisual;
    private float medioAlto;
    private float fase;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        if (visual == null)
            visual = GetComponentInChildren<SpriteRenderer>();
        animador = visual.GetComponent<Animator>();
        escalaVisual = visual.transform.localScale;
        posicionVisual = visual.transform.localPosition;
        medioAlto = visual.sprite != null ? visual.sprite.bounds.extents.y : 0.5f;
        fase = Random.value * 10f;
    }

    void Update()
    {
        if (Muerto || visual == null)
            return;

        float vel = rb != null ? Mathf.Abs(rb.linearVelocity.x) : 0f;
        bool caminando = vel > 0.1f;
        float fps = caminando
            ? cuadrosPorSegundoCaminando * Mathf.Clamp(vel / 2f, 0.7f, 2f)
            : cuadrosPorSegundoQuieto;
        fase += Time.deltaTime * fps;

        if (animador != null && animador.enabled && animador.runtimeAnimatorController != null)
            // El Animator reproduce el clip; más rápido cuanto más rápido camina
            animador.speed = fps / Mathf.Max(0.01f, cuadrosPorSegundoCaminando);
        else if (cuadros != null && cuadros.Length > 0)
            visual.sprite = cuadros[(int)fase % cuadros.Length];

        float paso = Mathf.Abs(Mathf.Sin(fase * Mathf.PI));
        float aplastar = caminando ? paso * estiramiento : Mathf.Sin(Time.time * 3f + fase) * estiramiento * 0.5f;
        float salto = caminando ? paso * rebote : 0f;

        float sy = 1f - aplastar;
        visual.transform.localScale = new Vector3(escalaVisual.x * (1f + aplastar), escalaVisual.y * sy, escalaVisual.z);
        // Mantiene los pies en el suelo al aplastarse
        visual.transform.localPosition = posicionVisual
            + Vector3.down * (1f - sy) * medioAlto * escalaVisual.y
            + Vector3.up * salto;

        visual.color = Enojado
            ? Color.Lerp(Color.white, colorEnojado, 0.5f + 0.5f * Mathf.Sin(Time.time * 12f))
            : Color.white;
    }

    public void Morir()
    {
        if (Muerto)
            return;
        Muerto = true;

        foreach (Collider2D c in GetComponentsInChildren<Collider2D>())
            c.enabled = false;
        foreach (MonoBehaviour m in GetComponents<MonoBehaviour>())
            if (m != this) m.enabled = false;
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.bodyType = RigidbodyType2D.Kinematic;
        }

        Efectos.Destello(transform.position, new Color(1f, 1f, 0.8f), 12);
        StartCoroutine(Aplastar());
    }

    IEnumerator Aplastar()
    {
        float t = 0f;
        const float duracion = 0.45f;
        Color c = visual.color;
        while (t < duracion)
        {
            t += Time.deltaTime;
            float k = t / duracion;
            float sy = Mathf.Lerp(1f, 0.15f, Mathf.Min(1f, k * 2f));
            visual.transform.localScale = new Vector3(escalaVisual.x * (1f + 0.6f * k), escalaVisual.y * sy, escalaVisual.z);
            visual.transform.localPosition = posicionVisual + Vector3.down * (1f - sy) * medioAlto * escalaVisual.y;
            c.a = 1f - k;
            visual.color = c;
            yield return null;
        }
        Destroy(gameObject);
    }
}
