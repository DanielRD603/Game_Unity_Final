using UnityEngine;

public static class Efectos
{
    private static Sprite pixel;

    static Sprite Pixel()
    {
        if (pixel == null)
        {
            Texture2D tex = new Texture2D(2, 2);
            tex.filterMode = FilterMode.Point;
            tex.SetPixels(new[] { Color.white, Color.white, Color.white, Color.white });
            tex.Apply();
            pixel = Sprite.Create(tex, new Rect(0, 0, 2, 2), new Vector2(0.5f, 0.5f), 16f);
        }
        return pixel;
    }

    static ParticulaSimple Crear(Vector3 posicion, Color color, float tamano)
    {
        GameObject go = new GameObject("Particula");
        go.transform.position = posicion;
        go.transform.localScale = Vector3.one * tamano;
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = Pixel();
        sr.color = color;
        sr.sortingOrder = 20;
        return go.AddComponent<ParticulaSimple>();
    }

    public static void Destello(Vector3 posicion, Color color, int cantidad = 10)
    {
        for (int i = 0; i < cantidad; i++)
        {
            ParticulaSimple p = Crear(posicion, color, Random.Range(1.2f, 2.2f));
            p.velocidad = Random.insideUnitCircle.normalized * Random.Range(2f, 4.5f);
            p.vida = Random.Range(0.35f, 0.6f);
            p.gravedad = 4f;
        }
    }

    public static void Salpicadura(Vector3 posicion)
    {
        Color agua = new Color(0.75f, 0.92f, 1f);
        for (int i = 0; i < 14; i++)
        {
            ParticulaSimple p = Crear(posicion, agua, Random.Range(1.2f, 2.4f));
            p.velocidad = new Vector2(Random.Range(-2.5f, 2.5f), Random.Range(4f, 8f));
            p.vida = Random.Range(0.5f, 0.8f);
            p.gravedad = 18f;
        }
    }

 
    public static void Estela(SpriteRenderer origen, Color color)
    {
        GameObject go = new GameObject("Estela");
        go.transform.position = origen.transform.position;
        go.transform.localScale = origen.transform.lossyScale;
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = origen.sprite;
        sr.flipX = origen.flipX;
        sr.color = color;
        sr.sortingOrder = origen.sortingOrder - 1;
        ParticulaSimple p = go.AddComponent<ParticulaSimple>();
        p.vida = 0.25f;
        p.gravedad = 0f;
        p.encoger = false;
    }
}
