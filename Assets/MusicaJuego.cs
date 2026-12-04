using UnityEngine;

public class MusicaJuego : MonoBehaviour
{
    public AudioClip musica;
    [Range(0f, 1f)] public float volumen = 0.45f;
    [Range(0f, 1f)] public float volumenEnPausa = 0.15f;

    private static MusicaJuego instancia;
    private AudioSource fuente;
    private bool silenciada;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Iniciar()
    {
        if (instancia != null)
            return;
        AudioClip clip = Resources.Load<AudioClip>("Musica/musica_selva");
        if (clip == null)
        {
            Debug.LogWarning("No se encontró la música en Assets/Resources/Musica/musica_selva");
            return;
        }
        GameObject go = new GameObject("Musica");
        MusicaJuego m = go.AddComponent<MusicaJuego>();
        m.musica = clip;
    }

    void Awake()
    {
        if (instancia != null && instancia != this)
        {
            Destroy(gameObject);
            return;
        }
        instancia = this;
        DontDestroyOnLoad(gameObject);

        fuente = gameObject.AddComponent<AudioSource>();
        fuente.loop = true;
        fuente.playOnAwake = false;
        fuente.spatialBlend = 0f;
    }

    void Start()
    {
        fuente.clip = musica;
        fuente.volume = 0f;   
        fuente.Play();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.M))
        {
            silenciada = !silenciada;
            HUDJuego.Mensaje(silenciada ? "Música apagada" : "Música encendida");
        }

        float objetivo = silenciada ? 0f : (Time.timeScale == 0f ? volumenEnPausa : volumen);
        fuente.volume = Mathf.MoveTowards(fuente.volume, objetivo, Time.unscaledDeltaTime * 0.6f);
    }
}
