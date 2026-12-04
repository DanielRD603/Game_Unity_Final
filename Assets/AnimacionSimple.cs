using UnityEngine;

public class AnimacionSimple : MonoBehaviour
{
    public Sprite[] cuadros;
    public float cuadrosPorSegundo = 6f;
    [Tooltip("Cuánto sube y baja.")]
    public float flotar = 0.15f;
    public float velocidadFlotar = 2.5f;
    [Tooltip("Cuánto crece y se encoge (latido). 0 = nada.")]
    public float latido = 0.05f;

    private SpriteRenderer sr;
    private Vector3 posicionInicial;
    private Vector3 escalaInicial;
    private float fase;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        posicionInicial = transform.localPosition;
        escalaInicial = transform.localScale;
        fase = Random.value * 6f;
    }

    void Update()
    {
        if (sr != null && cuadros != null && cuadros.Length > 0)
            sr.sprite = cuadros[(int)(Time.time * cuadrosPorSegundo + fase) % cuadros.Length];

        transform.localPosition = posicionInicial + Vector3.up * Mathf.Sin(Time.time * velocidadFlotar + fase) * flotar;
        if (latido > 0f)
            transform.localScale = escalaInicial * (1f + Mathf.Sin(Time.time * 4f + fase) * latido);
    }
}
