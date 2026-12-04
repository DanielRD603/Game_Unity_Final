using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

// Construye todo el nivel con un clic:   Menú  Herramientas > Construir escenario
//  1. Importa los PNG de Assets/Escenografia como sprites pixel art y crea los Tiles.
//  2. Dibuja el nivel del MAPA en Tilemaps: suelo, decoración, agua y cascada.
//  3. Cámara que sigue al jugador + fondos con Parallax + efectos ambientales.
//  4. Jugador con vidas y poderes, checkpoints, pociones, enemigos animados y la interfaz.
// Se puede ejecutar las veces que quieras: rehace todo. Ctrl+Z lo deshace.
public static class ConstructorEscenario
{
    const string Carpeta = "Assets/Escenografia";
    const string CarpetaTiles = Carpeta + "/TilesCreados";
    const int PixelesPorUnidad = 16;        // 1 tile = 1 unidad de Unity
    const int PixelesPorUnidadFondos = 18;  // el fondo mide ~28 x 18 unidades

    // Esquina superior izquierda del mapa en celdas del Tilemap.
    const int OrigenX = -10;
    const int ArribaY = 14;

    // Leyenda:
    //   #  roca            X  caja            ~  agua (quita una vida)    |  cascada
    //   P  jugador         L  letrero         F  checkpoint (bandera)
    //   S  enemigo simple  C  enemigo complejo  A  abeja voladora
    //   m  moneda          b  banana          c  cerveza
    //   1  poción de doble salto   2  poción de velocidad   3  estrella (invencible)   h  corazón (vida extra)
    // Puedes editar este dibujo y volver a ejecutar el menú para cambiar el nivel.
    static readonly string[] Mapa =
    {
        "#################################                                                                           ##########################################",
        "#################################                                                                           ##########################################",
        "###############         #####                                                                                                   ###         ##########",
        "###############         #####                                                                                                   ###         ##########",
        "##                      #####                                                                                                   ###                 ##",
        "##                                                                                                                              ###                 ##",
        "##                                                                                                                              ###                 ##",
        "##                                                                                                                              ###                 ##",
        "##                                                                                                                                                  ##",
        "##                                                                                                                                                  ##",
        "##                                                                                  m                                                               ##",
        "##                                                                                                                                                  ##",
        "##                      A                                                               A                                                           ##",
        "##                                                                h                                                                     A           ##",
        "##                 b                                               C             c                                      A       c                   ##",
        "##               #####             c                       ||##########         ####                                          #####                 ##",
        "##                               #####                     ||##########                                             m                               ##",
        "##          m                                          m   ||##########                                           #####                     b       ##",
        "##        #####                                       ###  ||##########               ####          b                    ###              #####     ##",
        "##                             X                           ||##########                            ##                                               ##",
        "##  P  L                  S   XX        2   F              ||##########   F  1            S               F   3     S       C         S          m  ##",
        "##################################################~~~~~~~~~~~####################################~~~~~~~##############################################",
        "##################################################~~~~~~~~~~~####################################~~~~~~~##############################################",
        "######################################################################################################################################################"
    };

    static readonly (string archivo, float efectoX, float efectoY)[] CapasFondo =
    {
        ("fondo_0_cielo", 0.95f, 1.00f),
        ("fondo_1_lejos", 0.80f, 0.97f),
        ("fondo_2_medio", 0.60f, 0.95f),
        ("fondo_3_cerca", 0.40f, 0.93f),
    };

    static readonly string[] DecoracionSuelo = { "pasto", "pasto", "pasto2", "helecho", "helecho", "flor", "arbusto", "hongo", "roca" };

    const string RaizElementos = "Elementos del nivel";

    [MenuItem("Herramientas/Construir escenario")]
    public static void Construir()
    {
        if (EditorApplication.isPlaying)
        {
            EditorUtility.DisplayDialog("Construir escenario", "Sal del modo Play antes de construir el escenario.", "OK");
            return;
        }

        PrepararTexturas();
        int capaColeccionables = AsegurarCapa("Collectibles");
        DesactivarChoqueEntreEnemigos();
        Undo.SetCurrentGroupName("Construir escenario");
        int grupo = Undo.GetCurrentGroup();

        BorrarConstruccionAnterior();
        Tilemap suelo = CrearTilemaps();
        GameObject elementos = new GameObject(RaizElementos);
        Undo.RegisterCreatedObjectUndo(elementos, "Elementos");

        GameObject jugador = ColocarPersonajes(elementos.transform);
        ConfigurarCamara(suelo, jugador);
        CrearFondos();
        CrearAmbiente();
        CrearHUD();
        AjustarContadorYCanvas();
        AjustarColeccionables(capaColeccionables);
        DesactivarPlataformasViejas(suelo.transform.parent.gameObject);

        Undo.CollapseUndoOperations(grupo);
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Debug.Log("Escenario construido. Guarda la escena (Ctrl+S) y pulsa Play.");
    }

    // ================================================================ Texturas y tiles

    static void PrepararTexturas()
    {
        foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { Carpeta }))
        {
            string ruta = AssetDatabase.GUIDToAssetPath(guid);
            TextureImporter imp = AssetImporter.GetAtPath(ruta) as TextureImporter;
            if (imp == null) continue;

            int ppu = ruta.Contains("/Fondos/") ? PixelesPorUnidadFondos : PixelesPorUnidad;
            Vector4 borde = Vector4.zero;  // bordes para estirar paneles y botones sin deformarlos
            if (ruta.EndsWith("UI/panel.png")) borde = new Vector4(6, 6, 6, 6);
            else if (ruta.Contains("UI/boton_") && !ruta.EndsWith("boton_pausa.png")) borde = new Vector4(5, 4, 5, 4);

            TextureImporterSettings ajustes = new TextureImporterSettings();
            imp.ReadTextureSettings(ajustes);
            bool cambiar = imp.textureType != TextureImporterType.Sprite
                || imp.spriteImportMode != SpriteImportMode.Single
                || !Mathf.Approximately(imp.spritePixelsPerUnit, ppu)
                || imp.filterMode != FilterMode.Point
                || imp.textureCompression != TextureImporterCompression.Uncompressed
                || imp.mipmapEnabled
                || imp.spriteBorder != borde
                || ajustes.spriteMeshType != SpriteMeshType.FullRect;
            if (!cambiar) continue;

            imp.textureType = TextureImporterType.Sprite;
            imp.spriteImportMode = SpriteImportMode.Single;
            imp.ReadTextureSettings(ajustes);
            ajustes.spriteMeshType = SpriteMeshType.FullRect;
            ajustes.spriteAlignment = (int)SpriteAlignment.Center;
            imp.SetTextureSettings(ajustes);
            imp.spritePixelsPerUnit = ppu;
            imp.spriteBorder = borde;
            imp.filterMode = FilterMode.Point;   // pixel art nítido
            imp.textureCompression = TextureImporterCompression.Uncompressed;
            imp.mipmapEnabled = false;
            imp.alphaIsTransparency = true;
            imp.SaveAndReimport();
        }
    }

    static Sprite CargarSprite(string rutaSinExtension)
    {
        string ruta = $"{Carpeta}/{rutaSinExtension}.png";
        Sprite s = AssetDatabase.LoadAssetAtPath<Sprite>(ruta);
        if (s == null)
            Debug.LogError("No se encontró el sprite " + ruta);
        return s;
    }

    static Sprite[] CargarCuadros(string prefijo, int cantidad)
    {
        Sprite[] lista = new Sprite[cantidad];
        for (int i = 0; i < cantidad; i++)
            lista[i] = CargarSprite(prefijo + i);
        return lista;
    }

    static void AsegurarCarpetaTiles()
    {
        if (!AssetDatabase.IsValidFolder(CarpetaTiles))
            AssetDatabase.CreateFolder(Carpeta, "TilesCreados");
    }

    static readonly Dictionary<string, TileBase> cacheTiles = new Dictionary<string, TileBase>();

    // Crea (o reutiliza) un Tile en Assets/Escenografia/TilesCreados.
    // Esos Tiles se pueden arrastrar a la ventana Tile Palette para pintar a mano.
    static TileBase ObtenerTile(string rutaSprite, bool conColision)
    {
        if (cacheTiles.TryGetValue(rutaSprite, out TileBase enCache) && enCache != null)
            return enCache;
        AsegurarCarpetaTiles();

        string rutaTile = $"{CarpetaTiles}/{Path.GetFileName(rutaSprite)}.asset";
        Tile tile = AssetDatabase.LoadAssetAtPath<Tile>(rutaTile);
        if (tile == null)
        {
            tile = ScriptableObject.CreateInstance<Tile>();
            AssetDatabase.CreateAsset(tile, rutaTile);
        }
        tile.sprite = CargarSprite(rutaSprite);
        tile.colliderType = conColision ? Tile.ColliderType.Grid : Tile.ColliderType.None;
        EditorUtility.SetDirty(tile);
        cacheTiles[rutaSprite] = tile;
        return tile;
    }

    static TileBase ObtenerTileAnimado(string nombre, string prefijo, int cuadros, float velocidad, bool conColision)
    {
        if (cacheTiles.TryGetValue(nombre, out TileBase enCache) && enCache != null)
            return enCache;
        AsegurarCarpetaTiles();

        string rutaTile = $"{CarpetaTiles}/{nombre}.asset";
        TileAnimado tile = AssetDatabase.LoadAssetAtPath<TileAnimado>(rutaTile);
        if (tile == null)
        {
            tile = ScriptableObject.CreateInstance<TileAnimado>();
            AssetDatabase.CreateAsset(tile, rutaTile);
        }
        tile.cuadros = CargarCuadros(prefijo, cuadros);
        tile.velocidad = velocidad;
        tile.colision = conColision ? Tile.ColliderType.Grid : Tile.ColliderType.None;
        EditorUtility.SetDirty(tile);
        cacheTiles[nombre] = tile;
        return tile;
    }

    // ================================================================ Mapa

    static int Ancho => Mapa[0].Length;
    static int Alto => Mapa.Length;

    static char Celda(int col, int fila)
    {
        if (fila < 0 || fila >= Alto || col < 0 || col >= Mapa[fila].Length) return '#'; // fuera = roca
        return Mapa[fila][col];
    }

    static bool EsRoca(int col, int fila) => Celda(col, fila) == '#';
    // Para elegir el dibujo de la roca, el agua y las cajas cuentan como "tapadas" (no sale pasto debajo)
    static bool Tapado(int col, int fila) { char c = Celda(col, fila); return c == '#' || c == 'X' || c == '~'; }
    static bool Libre(int col, int fila) { char c = Celda(col, fila); return c != '#' && c != 'X' && c != '~' && c != '|'; }

    static Vector3Int CeldaTilemap(int col, int fila) => new Vector3Int(OrigenX + col, ArribaY - fila, 0);

    static GameObject CrearCapaTilemap(string nombre, Transform padre, int orden)
    {
        GameObject go = new GameObject(nombre, typeof(Tilemap), typeof(TilemapRenderer));
        go.transform.SetParent(padre, false);
        go.GetComponent<TilemapRenderer>().sortingOrder = orden;
        return go;
    }

    static Tilemap CrearTilemaps()
    {
        cacheTiles.Clear();
        int capaSuelo = LayerMask.NameToLayer("suelo");
        if (capaSuelo < 0) capaSuelo = 3;

        GameObject grid = new GameObject("Nivel (Tilemap)", typeof(Grid));

        // Suelo con colisión (capa "suelo" para los raycast del jugador y los enemigos)
        GameObject goSuelo = CrearCapaTilemap("Suelo", grid.transform, -5);
        goSuelo.layer = capaSuelo;
        Rigidbody2D rb = goSuelo.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Static;
        TilemapCollider2D colTiles = goSuelo.AddComponent<TilemapCollider2D>();
        colTiles.compositeOperation = Collider2D.CompositeOperation.Merge;
        goSuelo.AddComponent<CompositeCollider2D>().geometryType = CompositeCollider2D.GeometryType.Polygons;

        GameObject goDeco = CrearCapaTilemap("Decoracion", grid.transform, -4);
        GameObject goCascada = CrearCapaTilemap("Cascada", grid.transform, -3);
        GameObject goEspuma = CrearCapaTilemap("Espuma", grid.transform, 6);

        // Agua: va delante del jugador (semitransparente) y su colisión es un trigger
        GameObject goAgua = CrearCapaTilemap("Agua", grid.transform, 5);
        TilemapCollider2D colAgua = goAgua.AddComponent<TilemapCollider2D>();
        colAgua.isTrigger = true;
        goAgua.AddComponent<ZonaAgua>();

        Tilemap suelo = goSuelo.GetComponent<Tilemap>();
        Tilemap deco = goDeco.GetComponent<Tilemap>();
        Tilemap cascada = goCascada.GetComponent<Tilemap>();
        Tilemap espuma = goEspuma.GetComponent<Tilemap>();
        Tilemap agua = goAgua.GetComponent<Tilemap>();

        TileBase tAguaSup = ObtenerTileAnimado("agua_superficie", "Agua/agua_sup_", 4, 4f, true);
        TileBase tAgua = ObtenerTileAnimado("agua_profunda", "Agua/agua_", 2, 1.5f, true);
        TileBase tCascada = ObtenerTileAnimado("cascada", "Agua/cascada_", 4, 12f, false);
        TileBase tEspuma = ObtenerTileAnimado("cascada_espuma", "Agua/cascada_base_", 3, 8f, false);

        for (int fila = 0; fila < Alto; fila++)
        {
            for (int col = 0; col < Ancho; col++)
            {
                char c = Celda(col, fila);
                Vector3Int celda = CeldaTilemap(col, fila);
                if (c == '#')
                {
                    // "Autotile": el dibujo depende de qué vecinos están libres
                    int mascara = (Tapado(col, fila - 1) ? 0 : 1)   // arriba libre -> musgo
                                | (Tapado(col + 1, fila) ? 0 : 2)
                                | (Tapado(col, fila + 1) ? 0 : 4)
                                | (Tapado(col - 1, fila) ? 0 : 8);
                    string nombre = $"Tiles/suelo_{mascara:00}";
                    if (mascara == 0)
                    {
                        int variante = (col * 7 + fila * 13) % 4;
                        if (variante > 0) nombre += "_v" + variante;
                    }
                    suelo.SetTile(celda, ObtenerTile(nombre, true));
                }
                else if (c == 'X')
                {
                    suelo.SetTile(celda, ObtenerTile("Tiles/caja", true));
                }
                else if (c == '~')
                {
                    agua.SetTile(celda, Celda(col, fila - 1) == '~' ? tAgua : tAguaSup);
                    if (Celda(col, fila - 1) == '|')
                        espuma.SetTile(celda, tEspuma);
                }
                else if (c == '|')
                {
                    cascada.SetTile(celda, tCascada);
                }
            }
        }

        // Decoración aleatoria (semilla fija: siempre sale igual)
        System.Random azar = new System.Random(42);
        for (int fila = 0; fila < Alto; fila++)
        {
            for (int col = 0; col < Ancho; col++)
            {
                if (!Libre(col, fila)) continue;
                if (EsRoca(col, fila + 1) && fila + 1 < Alto && azar.NextDouble() < 0.45)
                {
                    string d = DecoracionSuelo[azar.Next(DecoracionSuelo.Length)];
                    deco.SetTile(CeldaTilemap(col, fila), ObtenerTile("Decoracion/" + d, false));
                }
                else if (fila > 0 && EsRoca(col, fila - 1) && azar.NextDouble() < 0.3)
                {
                    int largo = azar.Next(1, 6);
                    for (int k = 0; k < largo; k++)
                    {
                        int f = fila + k;
                        if (!Libre(col, f) || !Libre(col, f + 1)) break;
                        string d = k == largo - 1 ? "liana_fin" : "liana";
                        deco.SetTile(CeldaTilemap(col, f), ObtenerTile("Decoracion/" + d, false));
                    }
                }
            }
        }

        foreach (Tilemap t in new[] { suelo, deco, cascada, espuma, agua })
            t.CompressBounds();
        AssetDatabase.SaveAssets();
        Undo.RegisterCreatedObjectUndo(grid, "Crear Tilemap");
        return suelo;
    }

    // ================================================================ Personajes y objetos

    static GameObject ColocarPersonajes(Transform elementos)
    {
        var posiciones = new Dictionary<char, List<Vector3Int>>();
        for (int fila = 0; fila < Alto; fila++)
            for (int col = 0; col < Ancho; col++)
            {
                char c = Celda(col, fila);
                if ("#X~| ".IndexOf(c) >= 0) continue;
                if (!posiciones.ContainsKey(c)) posiciones[c] = new List<Vector3Int>();
                posiciones[c].Add(CeldaTilemap(col, fila));
            }

        // --- Jugador: vidas y poderes ---
        GameObject jugador = GameObject.FindGameObjectWithTag("Player");
        if (jugador != null)
        {
            if (posiciones.TryGetValue('P', out var pj))
                ColocarDePie(jugador, pj[0]);
            SistemaVidas vidas = jugador.GetComponent<SistemaVidas>();
            if (vidas == null) vidas = Undo.AddComponent<SistemaVidas>(jugador);
            Undo.RecordObject(vidas, "Vidas");
            vidas.alturaMinima = ArribaY - Alto - 6;
            if (jugador.GetComponent<PoderesJugador>() == null)
                Undo.AddComponent<PoderesJugador>(jugador);
            Rigidbody2D rb = jugador.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                Undo.RecordObject(rb, "Interpolar jugador");
                rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            }
        }

        // --- Enemigos existentes: nuevo dibujo animado (hongos) y se duplican ---
        var simples = new List<GameObject>();
        var complejos = new List<GameObject>();
        foreach (GameObject e in GameObject.FindGameObjectsWithTag("Enemy"))
        {
            if (e.GetComponent<SimpleEnemy>() != null) simples.Add(e);
            else if (e.GetComponent<ComplexEnemy>() != null) complejos.Add(e);
        }
        Sprite[] hongo = CargarCuadros("Enemigos/hongo_", 4);
        Sprite[] hongoMorado = CargarCuadros("Enemigos/hongo_morado_", 4);
        foreach (GameObject e in simples)
            PrepararEnemigo(e, hongo, 1.3f, new Vector2(0.95f, 1.1f), new Vector2(0f, -0.07f), 8f, "hongo_caminar");
        foreach (GameObject e in complejos)
            PrepararEnemigo(e, hongoMorado, 1.35f, new Vector2(1.15f, 1.3f), new Vector2(0f, -0.1f), 10f, "hongo_morado_caminar");
        Repartir(simples, posiciones, 'S', true);
        Repartir(complejos, posiciones, 'C', true);

        // --- Objetos para recoger: ahora flotan ---
        var monedas = new List<GameObject>();
        var bananas = new List<GameObject>();
        var cervezas = new List<GameObject>();
        foreach (GameObject o in GameObject.FindGameObjectsWithTag("Collectible"))
        {
            string n = o.name.ToLower();
            if (n.StartsWith("moneda")) monedas.Add(o);
            else if (n.StartsWith("banana")) bananas.Add(o);
            else if (n.StartsWith("cerveza")) cervezas.Add(o);
            if (o.GetComponent<AnimacionSimple>() == null)
            {
                AnimacionSimple a = Undo.AddComponent<AnimacionSimple>(o);
                a.flotar = 0.12f;
                a.latido = 0.04f;
            }
        }
        Repartir(monedas, posiciones, 'm', false);
        Repartir(bananas, posiciones, 'b', false);
        Repartir(cervezas, posiciones, 'c', false);

        // --- Elementos nuevos ---
        CrearPorSimbolo(posiciones, 'A', elementos, CrearAbeja);
        CrearPorSimbolo(posiciones, 'F', elementos, CrearCheckpoint);
        CrearPorSimbolo(posiciones, 'L', elementos, CrearLetrero);
        CrearPorSimbolo(posiciones, '1', elementos, (c, p) => CrearPoder(c, p, "Objetos/pocion_salto", TipoObjetoPoder.DobleSalto));
        CrearPorSimbolo(posiciones, '2', elementos, (c, p) => CrearPoder(c, p, "Objetos/pocion_velocidad", TipoObjetoPoder.Velocidad));
        CrearPorSimbolo(posiciones, '3', elementos, (c, p) => CrearPoder(c, p, "Objetos/estrella", TipoObjetoPoder.Invencible));
        CrearPorSimbolo(posiciones, 'h', elementos, (c, p) => CrearPoder(c, p, "Objetos/corazon", TipoObjetoPoder.VidaExtra));

        return jugador;
    }

    // Cambia el dibujo de un enemigo por uno animado: el sprite pasa a un hijo "Visual".
    static void PrepararEnemigo(GameObject e, Sprite[] cuadros, float escala, Vector2 tamColision, Vector2 offsetColision, float fps, string nombreAnimacion)
    {
        Undo.RecordObject(e.transform, "Enemigo");
        e.transform.localScale = new Vector3(escala, escala, 1f);

        SpriteRenderer srRaiz = e.GetComponent<SpriteRenderer>();
        int orden = 1;
        if (srRaiz != null)
        {
            Undo.RecordObject(srRaiz, "Enemigo");
            srRaiz.enabled = false;
        }
        Animator animator = e.GetComponent<Animator>();
        if (animator != null)
        {
            Undo.RecordObject(animator, "Enemigo");
            animator.enabled = false;
        }

        Transform visual = e.transform.Find("Visual");
        if (visual == null)
        {
            GameObject go = new GameObject("Visual");
            Undo.RegisterCreatedObjectUndo(go, "Visual");
            go.transform.SetParent(e.transform, false);
            go.AddComponent<SpriteRenderer>();
            visual = go.transform;
        }
        SpriteRenderer sr = visual.GetComponent<SpriteRenderer>();
        Undo.RecordObject(sr, "Visual");
        sr.sprite = cuadros[0];
        sr.sortingOrder = orden;

        BoxCollider2D caja = e.GetComponent<BoxCollider2D>();
        if (caja == null) caja = Undo.AddComponent<BoxCollider2D>(e);
        Undo.RecordObject(caja, "Colision");
        caja.size = tamColision;
        caja.offset = offsetColision;

        AnimacionEnemigo anim = e.GetComponent<AnimacionEnemigo>();
        if (anim == null) anim = Undo.AddComponent<AnimacionEnemigo>(e);
        Undo.RecordObject(anim, "Animacion");
        anim.visual = sr;
        anim.cuadros = cuadros;
        anim.cuadrosPorSegundoCaminando = fps;

        // Animación con Animator (clip + controlador)
        Animator animVisual = visual.GetComponent<Animator>();
        if (animVisual == null) animVisual = Undo.AddComponent<Animator>(visual.gameObject);
        Undo.RecordObject(animVisual, "Animator");
        animVisual.runtimeAnimatorController = CrearControlador(nombreAnimacion, CrearClip(nombreAnimacion, cuadros, fps));
    }

    static void CrearPorSimbolo(Dictionary<char, List<Vector3Int>> posiciones, char simbolo, Transform padre,
        System.Func<Vector3Int, Transform, GameObject> crear)
    {
        if (!posiciones.TryGetValue(simbolo, out var lugares)) return;
        foreach (Vector3Int celda in lugares)
            crear(celda, padre);
    }

    static GameObject NuevoObjeto(string nombre, Transform padre, Sprite sprite, int orden)
    {
        GameObject go = new GameObject(nombre);
        go.transform.SetParent(padre, false);
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = orden;
        return go;
    }

    static GameObject CrearAbeja(Vector3Int celda, Transform padre)
    {
        int capaEnemigos = LayerMask.NameToLayer("Enemies");
        GameObject go = new GameObject("Abeja");
        go.transform.SetParent(padre, false);
        go.tag = "Enemy";
        if (capaEnemigos >= 0) go.layer = capaEnemigos;
        go.transform.position = CentroCelda(celda);
        go.transform.localScale = new Vector3(1.4f, 1.4f, 1f);

        Rigidbody2D rb = go.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        BoxCollider2D cajaAbeja = go.AddComponent<BoxCollider2D>();
        cajaAbeja.size = new Vector2(0.75f, 0.6f);
        cajaAbeja.offset = new Vector2(0f, -0.05f);

        Sprite[] cuadros = CargarCuadros("Enemigos/abeja_", 3);
        GameObject visual = NuevoObjeto("Visual", go.transform, cuadros[0], 2);
        AnimacionEnemigo anim = go.AddComponent<AnimacionEnemigo>();
        anim.visual = visual.GetComponent<SpriteRenderer>();
        anim.cuadros = cuadros;
        anim.cuadrosPorSegundoQuieto = 14f;   // aleteo rápido
        anim.cuadrosPorSegundoCaminando = 14f;
        anim.estiramiento = 0.03f;
        visual.AddComponent<Animator>().runtimeAnimatorController =
            CrearControlador("abeja_volar", CrearClip("abeja_volar", cuadros, 14f));
        go.AddComponent<EnemigoVolador>();
        Undo.RegisterCreatedObjectUndo(go, "Abeja");
        return go;
    }

    static GameObject CrearCheckpoint(Vector3Int celda, Transform padre)
    {
        GameObject go = NuevoObjeto("Checkpoint", padre, CargarSprite("Objetos/bandera_off"), -1);
        BoxCollider2D col = go.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        col.size = new Vector2(1f, 2f);
        Checkpoint cp = go.AddComponent<Checkpoint>();
        cp.banderaApagada = CargarSprite("Objetos/bandera_off");
        cp.banderaActiva = CargarCuadros("Objetos/bandera_on_", 3);
        go.transform.position = new Vector3(celda.x + 0.5f, celda.y + 1f, 0f);
        Undo.RegisterCreatedObjectUndo(go, "Checkpoint");
        return go;
    }

    static GameObject CrearLetrero(Vector3Int celda, Transform padre)
    {
        Sprite s = CargarSprite("Decoracion/letrero");
        GameObject go = NuevoObjeto("Letrero", padre, s, -2);
        float medio = s != null ? s.bounds.extents.y : 0.75f;
        go.transform.position = new Vector3(celda.x + 0.5f, celda.y + medio, 0f);
        Undo.RegisterCreatedObjectUndo(go, "Letrero");
        return go;
    }

    static GameObject CrearPoder(Vector3Int celda, Transform padre, string sprite, TipoObjetoPoder tipo)
    {
        GameObject go = NuevoObjeto("Poder " + tipo, padre, CargarSprite(sprite), 3);
        go.transform.position = CentroCelda(celda);
        go.transform.localScale = new Vector3(1.2f, 1.2f, 1f);
        CircleCollider2D col = go.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.45f;
        PoderEspecial p = go.AddComponent<PoderEspecial>();
        p.tipo = tipo;
        AnimacionSimple a = go.AddComponent<AnimacionSimple>();
        a.flotar = 0.18f;
        a.latido = 0.08f;
        Undo.RegisterCreatedObjectUndo(go, "Poder");
        return go;
    }

    static void Repartir(List<GameObject> originales, Dictionary<char, List<Vector3Int>> posiciones, char simbolo, bool dePie)
    {
        if (!posiciones.TryGetValue(simbolo, out var lugares)) return;
        if (originales.Count == 0)
        {
            Debug.LogWarning($"No hay ningún objeto en la escena para el símbolo '{simbolo}' del mapa.");
            return;
        }
        originales.Sort((a, b) => string.CompareOrdinal(a.name, b.name));
        GameObject molde = originales[0];
        int extra = 1;

        for (int i = 0; i < lugares.Count; i++)
        {
            GameObject obj;
            if (i < originales.Count)
            {
                obj = originales[i];
            }
            else
            {
                obj = Object.Instantiate(molde, molde.transform.parent);
                obj.name = $"{molde.name} (extra {extra++})";
                Undo.RegisterCreatedObjectUndo(obj, "Duplicar");
            }
            if (dePie) ColocarDePie(obj, lugares[i]);
            else Colocar(obj, CentroCelda(lugares[i]));
        }
        // Si sobran originales (el mapa tiene menos símbolos), se esconden
        for (int i = lugares.Count; i < originales.Count; i++)
        {
            Undo.RecordObject(originales[i], "Esconder");
            originales[i].SetActive(false);
        }
    }

    static Vector3 CentroCelda(Vector3Int celda) => new Vector3(celda.x + 0.5f, celda.y + 0.5f, 0f);

    static void Colocar(GameObject obj, Vector3 pos)
    {
        Undo.RecordObject(obj.transform, "Mover");
        pos.z = obj.transform.position.z;
        obj.transform.position = pos;
    }

    // Pone los pies del objeto (parte baja de su colisión) sobre el suelo de la celda.
    static void ColocarDePie(GameObject obj, Vector3Int celda)
    {
        float pies = DistanciaPivoteAPies(obj);
        Colocar(obj, new Vector3(celda.x + 0.5f, celda.y + pies + 0.05f, 0f));
    }

    static float DistanciaPivoteAPies(GameObject obj)
    {
        float escalaY = Mathf.Abs(obj.transform.lossyScale.y);
        if (obj.TryGetComponent(out BoxCollider2D caja))
            return -(caja.offset.y - caja.size.y * 0.5f) * escalaY;
        if (obj.TryGetComponent(out CapsuleCollider2D capsula))
            return -(capsula.offset.y - capsula.size.y * 0.5f) * escalaY;
        if (obj.TryGetComponent(out CircleCollider2D circulo))
            return -(circulo.offset.y - circulo.radius) * escalaY;
        if (obj.TryGetComponent(out Renderer render))
            return obj.transform.position.y - render.bounds.min.y;
        return 0.5f;
    }

    // ================================================================ Cámara, fondos, ambiente e interfaz

    static void ConfigurarCamara(Tilemap suelo, GameObject jugador)
    {
        Camera cam = Camera.main;
        if (cam == null)
        {
            Debug.LogWarning("No hay Main Camera en la escena.");
            return;
        }
        CamaraSeguimiento seguir = cam.GetComponent<CamaraSeguimiento>();
        if (seguir == null) seguir = Undo.AddComponent<CamaraSeguimiento>(cam.gameObject);
        Undo.RecordObject(seguir, "Configurar cámara");
        seguir.objetivo = jugador != null ? jugador.transform : null;
        seguir.limites = suelo;

        if (jugador != null)
        {
            Undo.RecordObject(cam.transform, "Mover cámara");
            cam.transform.position = new Vector3(jugador.transform.position.x, jugador.transform.position.y + 1.5f, cam.transform.position.z);
        }
    }

    static void CrearFondos()
    {
        Camera cam = Camera.main;
        Vector3 centro = cam != null ? cam.transform.position : Vector3.zero;

        GameObject raiz = new GameObject("Fondos Parallax");
        raiz.transform.position = new Vector3(centro.x, centro.y, 0f);

        for (int i = 0; i < CapasFondo.Length; i++)
        {
            var capa = CapasFondo[i];
            Sprite sprite = CargarSprite("Fondos/" + capa.archivo);
            if (sprite == null) continue;

            GameObject go = new GameObject(capa.archivo);
            go.transform.SetParent(raiz.transform, false);
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = -100 + i;
            sr.drawMode = SpriteDrawMode.Tiled;
            sr.tileMode = SpriteTileMode.Continuous;
            sr.size = new Vector2(sprite.bounds.size.x * 3f, sprite.bounds.size.y);

            Parallax p = go.AddComponent<Parallax>();
            p.efectoX = capa.efectoX;
            p.efectoY = capa.efectoY;
        }
        Undo.RegisterCreatedObjectUndo(raiz, "Crear fondos");
    }

    static void CrearAmbiente()
    {
        GameObject go = new GameObject("Ambiente");
        EfectosAmbientales e = go.AddComponent<EfectosAmbientales>();
        e.luciernaga = CargarSprite("Efectos/luciernaga");
        e.hojas = CargarCuadros("Efectos/hoja_", 2);
        e.rayoDeLuz = CargarSprite("Efectos/rayo_luz");
        Undo.RegisterCreatedObjectUndo(go, "Ambiente");
    }

    static void CrearHUD()
    {
        GameObject go = new GameObject("HUD");
        HUDJuego hud = go.AddComponent<HUDJuego>();
        hud.corazonLleno = CargarSprite("UI/corazon_lleno");
        hud.corazonVacio = CargarSprite("UI/corazon_vacio");
        hud.iconoMoneda = CargarSprite("UI/icono_moneda");
        hud.iconoBanana = CargarSprite("UI/icono_banana");
        hud.iconoCerveza = CargarSprite("UI/icono_cerveza");
        hud.iconoDobleSalto = CargarSprite("Objetos/pocion_salto");
        hud.iconoVelocidad = CargarSprite("Objetos/pocion_velocidad");
        hud.iconoInvencible = CargarSprite("Objetos/estrella");
        hud.botonPausa = CargarSprite("UI/boton_pausa");
        hud.panel = CargarSprite("UI/panel");
        hud.botonVerde = CargarSprite("UI/boton_verde");
        hud.botonNaranja = CargarSprite("UI/boton_naranja");
        hud.botonRojo = CargarSprite("UI/boton_rojo");
        Undo.RegisterCreatedObjectUndo(go, "HUD");
    }

    // ================================================================ Ajustes pedidos en la guía

    // Crea una capa (Layer) si no existe y devuelve su número.
    static int AsegurarCapa(string nombre)
    {
        int existente = LayerMask.NameToLayer(nombre);
        if (existente >= 0) return existente;

        SerializedObject tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        SerializedProperty capas = tagManager.FindProperty("layers");
        for (int i = 6; i < capas.arraySize; i++)
        {
            SerializedProperty capa = capas.GetArrayElementAtIndex(i);
            if (string.IsNullOrEmpty(capa.stringValue))
            {
                capa.stringValue = nombre;
                tagManager.ApplyModifiedPropertiesWithoutUndo();
                return i;
            }
        }
        Debug.LogWarning("No hay espacio para crear la capa " + nombre);
        return 0;
    }

    // Layer Collision Matrix: los enemigos no chocan entre ellos.
    static void DesactivarChoqueEntreEnemigos()
    {
        int enemigos = LayerMask.NameToLayer("Enemies");
        if (enemigos < 0) return;

        Physics2D.IgnoreLayerCollision(enemigos, enemigos, true);
        SerializedObject fisica = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/Physics2DSettings.asset")[0]);
        SerializedProperty matriz = fisica.FindProperty("m_LayerCollisionMatrix");
        if (matriz != null && matriz.isArray && enemigos < matriz.arraySize)
        {
            SerializedProperty fila = matriz.GetArrayElementAtIndex(enemigos);
            fila.uintValue = fila.uintValue & ~(1u << enemigos);
            fisica.ApplyModifiedPropertiesWithoutUndo();
        }
        AssetDatabase.SaveAssets();
    }

    // Objetos coleccionables: BoxCollider2D con IsTrigger y capa "Collectibles".
    static void AjustarColeccionables(int capa)
    {
        foreach (GameObject o in GameObject.FindGameObjectsWithTag("Collectible"))
        {
            foreach (Collider2D otro in o.GetComponents<Collider2D>())
                if (!(otro is BoxCollider2D))
                    Undo.DestroyObjectImmediate(otro);

            BoxCollider2D caja = o.GetComponent<BoxCollider2D>();
            if (caja == null) caja = Undo.AddComponent<BoxCollider2D>(o);
            Undo.RecordObject(caja, "Coleccionable");
            caja.isTrigger = true;
            SpriteRenderer sr = o.GetComponent<SpriteRenderer>();
            if (sr != null && sr.sprite != null)
            {
                caja.size = sr.sprite.bounds.size;
                caja.offset = sr.sprite.bounds.center;
            }

            Undo.RecordObject(o, "Capa");
            o.layer = capa;
        }
    }

    // El Canvas del ContadorJuego usa la cámara principal (Screen Space - Camera).
    static void AjustarContadorYCanvas()
    {
        foreach (GameObject raiz in SceneManager.GetActiveScene().GetRootGameObjects())
        {
            ContadorJuego contador = raiz.GetComponentInChildren<ContadorJuego>(true);
            if (contador == null) continue;

            // El texto ContadorJuego se deja oculto: los números se ven en el marcador con iconos (HUD).
            // El contador sigue funcionando y sigue vinculado al jugador.
            if (contador.TryGetComponent(out TextMeshProUGUI texto))
            {
                Undo.RecordObject(texto, "Contador");
                texto.enabled = false;
            }

            Canvas canvas = contador.GetComponentInParent<Canvas>(true);
            if (canvas != null)
            {
                Undo.RecordObject(canvas, "Canvas");
                canvas.renderMode = RenderMode.ScreenSpaceCamera;
                canvas.worldCamera = Camera.main;
                canvas.planeDistance = 5f;
                canvas.sortingOrder = 30;

                // Misma escala que la interfaz nueva: el texto se adapta al tamaño de la pantalla
                UnityEngine.UI.CanvasScaler escalador = canvas.GetComponent<UnityEngine.UI.CanvasScaler>();
                if (escalador == null) escalador = Undo.AddComponent<UnityEngine.UI.CanvasScaler>(canvas.gameObject);
                Undo.RecordObject(escalador, "Escala del Canvas");
                escalador.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
                escalador.referenceResolution = new Vector2(1920f, 1080f);
                escalador.matchWidthOrHeight = 0.5f;
            }
        }
    }

    // ================================================================ Animaciones (Animator)

    const string CarpetaAnimaciones = Carpeta + "/Animaciones";

    static AnimationClip CrearClip(string nombre, Sprite[] cuadros, float fps)
    {
        if (!AssetDatabase.IsValidFolder(CarpetaAnimaciones))
            AssetDatabase.CreateFolder(Carpeta, "Animaciones");

        string ruta = $"{CarpetaAnimaciones}/{nombre}.anim";
        AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(ruta);
        bool nuevo = clip == null;
        if (nuevo) clip = new AnimationClip();
        clip.frameRate = fps;

        EditorCurveBinding enlace = EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite");
        ObjectReferenceKeyframe[] claves = new ObjectReferenceKeyframe[cuadros.Length + 1];
        for (int i = 0; i < cuadros.Length; i++)
            claves[i] = new ObjectReferenceKeyframe { time = i / fps, value = cuadros[i] };
        claves[cuadros.Length] = new ObjectReferenceKeyframe { time = cuadros.Length / fps, value = cuadros[cuadros.Length - 1] };
        AnimationUtility.SetObjectReferenceCurve(clip, enlace, claves);

        AnimationClipSettings ajustes = AnimationUtility.GetAnimationClipSettings(clip);
        ajustes.loopTime = true;   // se repite
        AnimationUtility.SetAnimationClipSettings(clip, ajustes);

        if (nuevo) AssetDatabase.CreateAsset(clip, ruta);
        else EditorUtility.SetDirty(clip);
        return clip;
    }

    static AnimatorController CrearControlador(string nombre, AnimationClip clip)
    {
        string ruta = $"{CarpetaAnimaciones}/{nombre}.controller";
        AnimatorController controlador = AssetDatabase.LoadAssetAtPath<AnimatorController>(ruta);
        if (controlador == null)
        {
            controlador = AnimatorController.CreateAnimatorControllerAtPath(ruta);
            controlador.AddMotion(clip);
        }
        return controlador;
    }

    // ================================================================ Limpieza

    static void BorrarConstruccionAnterior()
    {
        string[] generados = { "Nivel (Tilemap)", "Fondos Parallax", RaizElementos, "Ambiente", "HUD" };
        foreach (GameObject raiz in SceneManager.GetActiveScene().GetRootGameObjects())
        {
            if (System.Array.IndexOf(generados, raiz.name) >= 0 || raiz.name.Contains("(extra "))
                Undo.DestroyObjectImmediate(raiz);
        }
    }

    // Las plataformas antiguas (sprites sueltos en la capa "suelo") se desactivan, no se borran.
    static void DesactivarPlataformasViejas(GameObject nivel)
    {
        int capaSuelo = LayerMask.NameToLayer("suelo");
        if (capaSuelo < 0) capaSuelo = 3;
        foreach (GameObject raiz in SceneManager.GetActiveScene().GetRootGameObjects())
        {
            if (raiz == nivel || raiz.layer != capaSuelo) continue;
            if (raiz.GetComponent<SpriteRenderer>() == null || raiz.GetComponent<Collider2D>() == null) continue;
            Undo.RecordObject(raiz, "Desactivar plataforma vieja");
            raiz.SetActive(false);
        }
    }
}
