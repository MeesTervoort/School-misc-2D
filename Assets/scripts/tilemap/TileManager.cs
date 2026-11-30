using UnityEngine;
using UnityEngine.Tilemaps;

public class TileManager : MonoBehaviour
{
    [SerializeField] Tilemap myTilemap;
    void Start()
    {
        
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Vector3 mousePosition = Input.mousePosition;
            Debug.Log("Mouse Position: " + mousePosition);

            Vector3 worldPosition = Camera.main.ScreenToWorldPoint(mousePosition);
            Debug.Log("World Position: " + worldPosition);

            Vector3Int cellPosition = myTilemap.WorldToCell(worldPosition);
            Debug.Log("Cell Position: " + cellPosition);

            myTilemap.SetTileFlags(cellPosition, TileFlags.None);
            myTilemap.SetColor(cellPosition, Color.pink);
        }
    }
}
