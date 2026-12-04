using UnityEngine;


[DefaultExecutionOrder(100)]
[RequireComponent(typeof(SpriteRenderer))]
public class Parallax : MonoBehaviour
{
    [Tooltip("1 = la capa va pegada a la cámara (muy lejos). 0 = se mueve como el escenario (muy cerca).")]
    [Range(0f, 1f)] public float efectoX = 0.5f;

    [Tooltip("Lo mismo pero en vertical. Valores cerca de 1 evitan que se vean los bordes.")]
    [Range(0f, 1f)] public float efectoY = 0.95f;

    [Tooltip("Cámara que se usa como referencia. Si está vacía usa la Main Camera.")]
    public Transform camara;

    private float anchoImagen;
    private Vector3 inicioCapa;
    private Vector3 inicioCamara;

    void Start()
    {
        if (camara == null && Camera.main != null)
            camara = Camera.main.transform;

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        anchoImagen = sr.sprite.bounds.size.x * Mathf.Abs(transform.lossyScale.x);

      
        inicioCamara = camara.position;
        inicioCapa = new Vector3(camara.position.x, camara.position.y, transform.position.z);
        transform.position = inicioCapa;
    }

    void LateUpdate()
    {
        if (camara == null)
            return;

        Vector3 movimiento = camara.position - inicioCamara;
        float x = inicioCapa.x + movimiento.x * efectoX;
        float y = inicioCapa.y + movimiento.y * efectoY;

        
        while (camara.position.x - x > anchoImagen * 0.5f)
        {
            inicioCapa.x += anchoImagen;
            x += anchoImagen;
        }
        while (camara.position.x - x < -anchoImagen * 0.5f)
        {
            inicioCapa.x -= anchoImagen;
            x -= anchoImagen;
        }

        transform.position = new Vector3(x, y, transform.position.z);
    }
}
