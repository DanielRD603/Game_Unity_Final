using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class ContadorJuego : MonoBehaviour
{
    public static ContadorJuego Instancia { get; private set; }

    private Dictionary<string, int> conteo = new Dictionary<string, int>()
    {
        { "Moneda", 0 },
        { "banana", 0 },
        { "cerveza", 0 }
    };
    private Dictionary<string, int> totales = new Dictionary<string, int>()
    {
        { "Moneda", 0 },
        { "banana", 0 },
        { "cerveza", 0 }
    };
    private TextMeshProUGUI textMesh;
    private int totalObjetos;
    private int recogidos;

    public int Recogidos => recogidos;
    public int TotalObjetos => totalObjetos;

    void Awake()
    {
        Instancia = this;
        textMesh = GetComponent<TextMeshProUGUI>();
    }

    void Start()
    {
        foreach (GameObject obj in GameObject.FindGameObjectsWithTag("Collectible"))
        {
            totalObjetos++;
            string nombre = NombreBase(obj.name);
            if (totales.ContainsKey(nombre))
                totales[nombre]++;
        }
        Actualizar();
    }

    public int Cantidad(string nombre) => conteo.TryGetValue(nombre, out int v) ? v : 0;
    public int Total(string nombre) => totales.TryGetValue(nombre, out int v) ? v : 0;

    public void Sumar(string nombre)
    {
        recogidos++;
        nombre = NombreBase(nombre);
        if (conteo.ContainsKey(nombre))
            conteo[nombre]++;
        Actualizar();

        // Primero se actualiza el contador y después se muestra la victoria
        if (recogidos >= totalObjetos)
            PantallaFinal.Mostrar("¡Ganaste!");
    }

    static string NombreBase(string nombre)
    {
        int parentesis = nombre.IndexOf(" (");
        return parentesis >= 0 ? nombre.Substring(0, parentesis) : nombre;
    }

    void Actualizar()
    {
        if (textMesh == null)
            return;
        textMesh.text = $"Monedas {Cantidad("Moneda")}/{Total("Moneda")}   |   " +
                        $"Bananas {Cantidad("banana")}/{Total("banana")}   |   " +
                        $"Cervezas {Cantidad("cerveza")}/{Total("cerveza")}";
    }
}
