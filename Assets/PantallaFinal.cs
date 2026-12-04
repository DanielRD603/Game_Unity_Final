using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class PantallaFinal : MonoBehaviour
{
    private static PantallaFinal instancia;

    public static bool Visible => instancia != null;

    public static void Mostrar(string titulo)
    {
        if (instancia != null)
            return;

        GameObject obj = new GameObject("PantallaFinal");
        instancia = obj.AddComponent<PantallaFinal>();
        instancia.CrearInterfaz(titulo);
        Time.timeScale = 0f;
    }

    void CrearInterfaz(string titulo)
    {
        bool gano = titulo.Contains("Ganaste");

        Canvas canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;

        CanvasScaler escalador = gameObject.AddComponent<CanvasScaler>();
        escalador.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        escalador.referenceResolution = new Vector2(1920f, 1080f);
        escalador.matchWidthOrHeight = 0.5f;

        gameObject.AddComponent<GraphicRaycaster>();

        GameObject fondo = CrearRect("Fondo", transform);
        Estirar(fondo.GetComponent<RectTransform>());
        fondo.AddComponent<Image>().color = new Color(0.02f, 0.08f, 0.06f, 0.75f);

  
        GameObject marco = CrearRect("Marco", fondo.transform);
        marco.GetComponent<RectTransform>().sizeDelta = new Vector2(820f, 520f);
        marco.AddComponent<Image>().color = new Color(0.36f, 0.22f, 0.11f, 1f);

        GameObject ventana = CrearRect("Ventana", marco.transform);
        RectTransform rtVentana = ventana.GetComponent<RectTransform>();
        rtVentana.sizeDelta = new Vector2(780f, 480f);
        ventana.AddComponent<Image>().color = new Color(0.1f, 0.24f, 0.17f, 0.97f);

        Color colorTitulo = gano ? new Color(1f, 0.85f, 0.25f) : new Color(1f, 0.42f, 0.38f);
        TextMeshProUGUI tTitulo = CrearTexto("Titulo", ventana.transform, titulo, 100, new Vector2(0f, 135f), new Vector2(740f, 150f));
        tTitulo.color = colorTitulo;
        tTitulo.fontStyle = FontStyles.Bold;
        tTitulo.outlineWidth = 0.2f;
        tTitulo.outlineColor = new Color32(30, 15, 5, 255);


        string resumen = "";
        if (ContadorJuego.Instancia != null)
        {
            ContadorJuego c = ContadorJuego.Instancia;
            resumen = $"Monedas {c.Cantidad("Moneda")}/{c.Total("Moneda")}   ·   " +
                      $"Bananas {c.Cantidad("banana")}/{c.Total("banana")}   ·   " +
                      $"Cervezas {c.Cantidad("cerveza")}/{c.Total("cerveza")}";
        }
        TextMeshProUGUI tResumen = CrearTexto("Resumen", ventana.transform, resumen, 34, new Vector2(0f, 25f), new Vector2(740f, 60f));
        tResumen.color = new Color(0.85f, 0.95f, 0.85f);

        CrearBoton("BotonReintentar", ventana.transform, "Volver a jugar", new Vector2(-170f, -130f),
            new Color(0.3f, 0.7f, 0.23f), VolverAJugar);
        CrearBoton("BotonSalir", ventana.transform, "Salir", new Vector2(170f, -130f),
            new Color(0.85f, 0.27f, 0.23f), Salir);

        StartCoroutine(Aparecer(marco.transform));
    }

   
    IEnumerator Aparecer(Transform t)
    {
        float k = 0f;
        while (k < 1f)
        {
            k += Time.unscaledDeltaTime * 4f;
            float s = 1f + 0.15f * Mathf.Sin(Mathf.Clamp01(k) * Mathf.PI);
            t.localScale = Vector3.one * Mathf.Min(1f, k) * s;
            yield return null;
        }
        t.localScale = Vector3.one;
    }

    void VolverAJugar()
    {
        Time.timeScale = 1f;
        instancia = null;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void Salir()
    {
        Time.timeScale = 1f;
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    GameObject CrearRect(string nombre, Transform padre)
    {
        GameObject obj = new GameObject(nombre, typeof(RectTransform));
        obj.transform.SetParent(padre, false);
        return obj;
    }

    void Estirar(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    TextMeshProUGUI CrearTexto(string nombre, Transform padre, string texto, float tamano, Vector2 posicion, Vector2 tamanoCaja)
    {
        GameObject obj = CrearRect(nombre, padre);
        RectTransform rt = obj.GetComponent<RectTransform>();
        rt.anchoredPosition = posicion;
        rt.sizeDelta = tamanoCaja;

        TextMeshProUGUI tmp = obj.AddComponent<TextMeshProUGUI>();
        tmp.text = texto;
        tmp.fontSize = tamano;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.white;
        return tmp;
    }

    void CrearBoton(string nombre, Transform padre, string texto, Vector2 posicion, Color color,
        UnityEngine.Events.UnityAction alPulsar)
    {
        GameObject obj = CrearRect(nombre, padre);
        RectTransform rt = obj.GetComponent<RectTransform>();
        rt.anchoredPosition = posicion;
        rt.sizeDelta = new Vector2(300f, 95f);

        Image imagen = obj.AddComponent<Image>();
        imagen.color = color;

        Button boton = obj.AddComponent<Button>();
        boton.targetGraphic = imagen;
        boton.onClick.AddListener(alPulsar);

        TextMeshProUGUI tmp = CrearTexto("Texto", obj.transform, texto, 40, Vector2.zero, Vector2.zero);
        tmp.fontStyle = FontStyles.Bold;
        Estirar(tmp.rectTransform);
    }

    void OnDestroy()
    {
        if (instancia == this)
            instancia = null;
    }
}
