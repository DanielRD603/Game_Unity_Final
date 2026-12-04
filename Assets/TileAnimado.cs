using UnityEngine;
using UnityEngine.Tilemaps;


[CreateAssetMenu(menuName = "Escenografia/Tile animado")]
public class TileAnimado : TileBase
{
    public Sprite[] cuadros;
    [Tooltip("Cuadros por segundo.")]
    public float velocidad = 6f;
    public Tile.ColliderType colision = Tile.ColliderType.None;

    public override void GetTileData(Vector3Int posicion, ITilemap tilemap, ref TileData datos)
    {
        datos.sprite = cuadros != null && cuadros.Length > 0 ? cuadros[0] : null;
        datos.color = Color.white;
        datos.colliderType = colision;
        datos.flags = TileFlags.LockTransform;
        datos.transform = Matrix4x4.identity;
    }

    public override bool GetTileAnimationData(Vector3Int posicion, ITilemap tilemap, ref TileAnimationData datos)
    {
        if (cuadros == null || cuadros.Length == 0)
            return false;
        datos.animatedSprites = cuadros;
        datos.animationSpeed = velocidad;
        datos.animationStartTime = 0f;
        return true;
    }
}
