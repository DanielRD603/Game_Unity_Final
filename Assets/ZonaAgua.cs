using UnityEngine;


public class ZonaAgua : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D otro)
    {
        Efectos.Salpicadura(otro.transform.position);

        if (otro.CompareTag("Player"))
        {
            SistemaVidas vidas = otro.GetComponent<SistemaVidas>();
            if (vidas != null)
                vidas.CaerAlAgua();
        }
        else if (otro.CompareTag("Enemy"))
        {
            AnimacionEnemigo anim = otro.GetComponent<AnimacionEnemigo>();
            if (anim != null) anim.Morir();
            else Destroy(otro.gameObject);
        }
    }
}
