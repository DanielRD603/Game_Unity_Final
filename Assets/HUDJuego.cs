using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class HUDJuego : MonoBehaviour
{
    [Header("Sprites (los asigna el constructor)")]
    public Sprite corazonLleno;
    public Sprite corazonVacio;
    public Sprite iconoMoneda;
    public Sprite iconoBanana;
    public Sprite iconoCerveza;
    public Sprite iconoDobleSalto;
    public Sprite iconoVelocidad;
    public Sprite iconoInvencible;
    public Sprite botonPausa;
    public Sprite panel;
    public Sprite botonVerde;
    public Sprite botonNaranja;
    public Sprite botonRojo;

    public static HUDJuego Instancia { get; private set; }

    private Image[] corazones = new Image[0];
    private TextMeshProUGUI textoMonedas, textoBananas, textoCervezas, textoMensaje, textoPoder;
    private GameObject grupoPoder, menuPausa;
    private Image iconoPoder;
    private RectTransform barraPoder;
    private Image rellenoPoder;
    private int vidasMostradas = -1;
    private string ultimoConteo = "";
    private Coroutine rutinaMensaje;

    void Awake()
    {
        Instancia = this;
    }

    void Start()
    {
        CrearInterfaz();
    }

    public static void Mensaje(string texto)
    {
        if (Instancia == null || Instancia.textoMensaje == null)
            return;
        if (Instancia.rutinaMensaje != null)
            Instancia.StopCoroutine(Instancia.rutinaMensaje);
        Instancia.rutinaMensaje = Instancia.StartCoroutine(Instancia.MostrarMensaje(texto));
    }


    void CrearInterfaz()
    {
        Canvas canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 50;
        CanvasScaler escalador = gameObject.AddComponent<CanvasScaler>();
        escalador.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        escalador.referenceResolution = new Vector2(1920f, 1080f);
        escalador.matchWidthOrHeight = 0.5f;
        gameObject.AddComponent<GraphicRaycaster>();

    
        int maximo = SistemaVidas.Instancia != null ? SistemaVidas.Instancia.vidasMaximas : 3;
        corazones = new Image[maximo];
        for (int i = 0; i < maximo; i++)
            corazones[i] = CrearImagen("Corazon" + i, transform, corazonLleno, new Vector2(40f + i * 92f, -36f), new Vector2(84f, 84f));

   
        textoMonedas = CrearContador("Monedas", iconoMoneda, -140f);
        textoBananas = CrearContador("Bananas", iconoBanana, -215f);
        textoCervezas = CrearContador("Cervezas", iconoCerveza, -290f);

       
        grupoPoder = CrearRect("Poder", transform);
        Anclar(grupoPoder.GetComponent<RectTransform>(), new Vector2(40f, -370f), new Vector2(380f, 70f));
        iconoPoder = CrearImagen("Icono", grupoPoder.transform, iconoDobleSalto, Vector2.zero, new Vector2(64f, 64f));
        textoPoder = CrearTexto("Nombre", grupoPoder.transform, "", 30, TextAlignmentOptions.Left);
        Anclar(textoPoder.rectTransform, new Vector2(78f, 0f), new Vector2(300f, 36f));
        GameObject fondoBarra = CrearRect("Barra", grupoPoder.transform);
        Anclar(fondoBarra.GetComponent<RectTransform>(), new Vector2(80f, -40f), new Vector2(240f, 20f));
        fondoBarra.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.55f);
        GameObject relleno = CrearRect("Relleno", fondoBarra.transform);
        barraPoder = relleno.GetComponent<RectTransform>();
        barraPoder.anchorMin = Vector2.zero;
        barraPoder.anchorMax = Vector2.one;
        barraPoder.offsetMin = new Vector2(3f, 3f);
        barraPoder.offsetMax = new Vector2(-3f, -3f);
        rellenoPoder = relleno.AddComponent<Image>();
        grupoPoder.SetActive(false);

   
        Image imgPausa = CrearImagen("BotonPausa", transform, botonPausa, Vector2.zero, new Vector2(96f, 96f));
        RectTransform rtPausa = imgPausa.rectTransform;
        rtPausa.anchorMin = rtPausa.anchorMax = rtPausa.pivot = new Vector2(1f, 1f);
        rtPausa.anchoredPosition = new Vector2(-36f, -36f);
        Button bPausa = imgPausa.gameObject.AddComponent<Button>();
        bPausa.targetGraphic = imgPausa;
        bPausa.onClick.AddListener(AlternarPausa);

       
        textoMensaje = CrearTexto("Mensaje", transform, "", 72, TextAlignmentOptions.Center);
        RectTransform rtMensaje = textoMensaje.rectTransform;
        rtMensaje.anchorMin = rtMensaje.anchorMax = rtMensaje.pivot = new Vector2(0.5f, 1f);
        rtMensaje.anchoredPosition = new Vector2(0f, -150f);
        rtMensaje.sizeDelta = new Vector2(1200f, 110f);
        textoMensaje.color = new Color(1f, 0.9f, 0.35f);
        textoMensaje.fontStyle = FontStyles.Bold;
        textoMensaje.outlineWidth = 0.25f;
        textoMensaje.gameObject.SetActive(false);

        CrearMenuPausa();
    }

    TextMeshProUGUI CrearContador(string nombre, Sprite icono, float y)
    {
        GameObject fila = CrearRect(nombre, transform);
        Anclar(fila.GetComponent<RectTransform>(), new Vector2(44f, y), new Vector2(300f, 64f));
        CrearImagen("Icono", fila.transform, icono, Vector2.zero, new Vector2(60f, 60f));
        TextMeshProUGUI t = CrearTexto("Texto", fila.transform, "0", 48, TextAlignmentOptions.Left);
        Anclar(t.rectTransform, new Vector2(74f, 0f), new Vector2(220f, 60f));
        return t;
    }

    void CrearMenuPausa()
    {
        menuPausa = CrearRect("MenuPausa", transform);
        RectTransform rt = menuPausa.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
        menuPausa.AddComponent<Image>().color = new Color(0.02f, 0.08f, 0.06f, 0.7f);

        GameObject ventana = CrearRect("Ventana", menuPausa.transform);
        ventana.GetComponent<RectTransform>().sizeDelta = new Vector2(640f, 600f);
        Image fondo = ventana.AddComponent<Image>();
        fondo.sprite = panel;
        fondo.type = Image.Type.Sliced;
        if (panel == null) fondo.color = new Color(0.45f, 0.29f, 0.15f);

        TextMeshProUGUI titulo = CrearTexto("Titulo", ventana.transform, "PAUSA", 90, TextAlignmentOptions.Center);
        titulo.rectTransform.anchoredPosition = new Vector2(0f, 200f);
        titulo.rectTransform.sizeDelta = new Vector2(600f, 120f);
        titulo.fontStyle = FontStyles.Bold;
        titulo.color = new Color(1f, 0.92f, 0.6f);

        CrearBoton(ventana.transform, "Continuar", botonVerde, new Vector2(0f, 60f), AlternarPausa);
        CrearBoton(ventana.transform, "Reiniciar", botonNaranja, new Vector2(0f, -70f), Reiniciar);
        CrearBoton(ventana.transform, "Salir", botonRojo, new Vector2(0f, -200f), Salir);

        menuPausa.SetActive(false);
    }

    void CrearBoton(Transform padre, string texto, Sprite sprite, Vector2 pos, UnityEngine.Events.UnityAction accion)
    {
        GameObject obj = CrearRect("Boton" + texto, padre);
        RectTransform rt = obj.GetComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(420f, 105f);
        Image img = obj.AddComponent<Image>();
        img.sprite = sprite;
        img.type = Image.Type.Sliced;
        Button b = obj.AddComponent<Button>();
        b.targetGraphic = img;
        b.onClick.AddListener(accion);
        TextMeshProUGUI t = CrearTexto("Texto", obj.transform, texto, 46, TextAlignmentOptions.Center);
        RectTransform rtt = t.rectTransform;
        rtt.anchorMin = Vector2.zero; rtt.anchorMax = Vector2.one;
        rtt.offsetMin = new Vector2(0f, 8f); rtt.offsetMax = Vector2.zero;
        t.fontStyle = FontStyles.Bold;
    }

  

    void Update()
    {
        if ((Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P)) && !PantallaFinal.Visible)
            AlternarPausa();
        if (PantallaFinal.Visible && menuPausa != null && menuPausa.activeSelf)
            menuPausa.SetActive(false);

        ActualizarVidas();
        ActualizarContadores();
        ActualizarPoder();
    }

    void ActualizarVidas()
    {
        SistemaVidas v = SistemaVidas.Instancia;
        if (v == null || v.Vidas == vidasMostradas)
            return;
        for (int i = 0; i < corazones.Length; i++)
        {
            bool lleno = i < v.Vidas;
            corazones[i].sprite = lleno ? corazonLleno : corazonVacio;
   
            bool cambio = vidasMostradas >= 0 && (i < vidasMostradas) != lleno;
            if (cambio)
                StartCoroutine(Latir(corazones[i].rectTransform));
        }
        vidasMostradas = v.Vidas;
    }

    void ActualizarContadores()
    {
        ContadorJuego c = ContadorJuego.Instancia;
        if (c == null)
            return;
        string m = $"{c.Cantidad("Moneda")}/{c.Total("Moneda")}";
        string b = $"{c.Cantidad("banana")}/{c.Total("banana")}";
        string ce = $"{c.Cantidad("cerveza")}/{c.Total("cerveza")}";
        string todo = m + b + ce;
        if (todo == ultimoConteo)
            return;
        if (ultimoConteo != "")
        {
            if (textoMonedas.text != m) StartCoroutine(Latir(textoMonedas.rectTransform.parent as RectTransform));
            if (textoBananas.text != b) StartCoroutine(Latir(textoBananas.rectTransform.parent as RectTransform));
            if (textoCervezas.text != ce) StartCoroutine(Latir(textoCervezas.rectTransform.parent as RectTransform));
        }
        textoMonedas.text = m;
        textoBananas.text = b;
        textoCervezas.text = ce;
        ultimoConteo = todo;
    }

    void ActualizarPoder()
    {
        PoderesJugador p = SistemaVidas.Instancia != null ? SistemaVidas.Instancia.GetComponent<PoderesJugador>() : null;
        bool activo = p != null && p.Activo != TipoPoder.Ninguno;
        if (grupoPoder.activeSelf != activo)
            grupoPoder.SetActive(activo);
        if (!activo)
            return;

        switch (p.Activo)
        {
            case TipoPoder.DobleSalto:
                iconoPoder.sprite = iconoDobleSalto; textoPoder.text = "Doble salto";
                rellenoPoder.color = new Color(0.35f, 0.7f, 1f); break;
            case TipoPoder.Velocidad:
                iconoPoder.sprite = iconoVelocidad; textoPoder.text = "Velocidad";
                rellenoPoder.color = new Color(1f, 0.8f, 0.15f); break;
            case TipoPoder.Invencible:
                iconoPoder.sprite = iconoInvencible; textoPoder.text = "Invencible";
                rellenoPoder.color = Color.HSVToRGB(Mathf.Repeat(Time.time, 1f), 0.6f, 1f); break;
        }
        float k = p.Duracion > 0f ? p.TiempoRestante / p.Duracion : 0f;
        barraPoder.anchorMax = new Vector2(Mathf.Clamp01(k), 1f);
    }


    void AlternarPausa()
    {
        if (PantallaFinal.Visible)
            return;
        bool pausar = !menuPausa.activeSelf;
        menuPausa.SetActive(pausar);
        Time.timeScale = pausar ? 0f : 1f;
    }

    void Reiniciar()
    {
        Time.timeScale = 1f;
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

  
    IEnumerator MostrarMensaje(string texto)
    {
        textoMensaje.text = texto;
        textoMensaje.gameObject.SetActive(true);
        RectTransform rt = textoMensaje.rectTransform;
        float t = 0f;
        const float duracion = 1.8f;
        while (t < duracion)
        {
            t += Time.unscaledDeltaTime;
            float entrada = Mathf.Clamp01(t / 0.15f);
            rt.localScale = Vector3.one * Mathf.Lerp(1.4f, 1f, entrada);
            Color c = textoMensaje.color;
            c.a = t > duracion - 0.4f ? (duracion - t) / 0.4f : 1f;
            textoMensaje.color = c;
            yield return null;
        }
        textoMensaje.gameObject.SetActive(false);
    }

    IEnumerator Latir(RectTransform rt)
    {
        if (rt == null) yield break;
        float t = 0f;
        while (t < 0.3f)
        {
            t += Time.unscaledDeltaTime;
            rt.localScale = Vector3.one * (1f + 0.35f * Mathf.Sin(Mathf.Clamp01(t / 0.3f) * Mathf.PI));
            yield return null;
        }
        rt.localScale = Vector3.one;
    }


    GameObject CrearRect(string nombre, Transform padre)
    {
        GameObject obj = new GameObject(nombre, typeof(RectTransform));
        obj.transform.SetParent(padre, false);
        return obj;
    }

   
    void Anclar(RectTransform rt, Vector2 pos, Vector2 tam)
    {
        rt.anchorMin = rt.anchorMax = new Vector2(0f, 1f);
        rt.pivot = new Vector2(0f, 1f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = tam;
    }

    Image CrearImagen(string nombre, Transform padre, Sprite sprite, Vector2 pos, Vector2 tam)
    {
        GameObject obj = CrearRect(nombre, padre);
        Image img = obj.AddComponent<Image>();
        img.sprite = sprite;
        img.preserveAspect = true;
        Anclar(img.rectTransform, pos, tam);
        return img;
    }

    TextMeshProUGUI CrearTexto(string nombre, Transform padre, string texto, float tamano, TextAlignmentOptions alineacion)
    {
        GameObject obj = CrearRect(nombre, padre);
        TextMeshProUGUI t = obj.AddComponent<TextMeshProUGUI>();
        t.text = texto;
        t.fontSize = tamano;
        t.alignment = alineacion;
        t.color = Color.white;
        t.outlineWidth = 0.2f;
        t.outlineColor = new Color32(20, 12, 5, 255);
        return t;
    }
}
