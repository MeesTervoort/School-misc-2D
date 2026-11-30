using UnityEngine;
using UnityEngine.Tilemaps;
public class Les3 : MonoBehaviour
{
    [SerializeField] private Tilemap MeTilemap;
    BoundsInt bounds;
    int xmin, ymin;
    int width, height;
    void Start()
    {
        bounds = MeTilemap.cellBounds;
        Debug.Log(bounds);
        xmin = bounds.xMin;
        ymin = bounds.yMin;
        width = bounds.size.x;
        height = bounds.size.y;


    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Vector3 mousePosition = Input.mousePosition;
            Vector3 worldPosition = Camera.main.ScreenToWorldPoint(mousePosition);
            worldPosition.z = 0;

            Vector3Int cellPosition = MeTilemap.WorldToCell(worldPosition);

            for (int i = 0; i < width; i++)
            {
                for (int j = 0; j < height; j++)
                {
                    Vector3Int currentCell = new Vector3Int(xmin + i, ymin + j, 0);

                    MeTilemap.SetTileFlags(cellPosition, TileFlags.None);

                    if (currentCell == cellPosition)
                    {
                        MeTilemap.SetColor(cellPosition, Color.pink);

                    }
                    else
                    {
                        MeTilemap.SetColor(currentCell, Color.white);
                    } 
                }
            }
        }
    }
}
