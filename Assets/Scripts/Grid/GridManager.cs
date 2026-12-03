using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class GridManager : MonoBehaviour
{
    [Header("Grid Settings")]
    [SerializeField] private float tileWidth = 1f;
    [SerializeField] private float tileHeight = 0.5f;
    [SerializeField] private Tile tilePrefab;
    public IEnumerable<Tile> AllTiles => tiles.Values;

    private readonly Dictionary<Vector2Int, Tile> tiles = new Dictionary<Vector2Int, Tile>();
    private Tilemap activeTilemap;
    

    public void BuildGridFromTilemap(Tilemap floorTilemap){
        ClearGrid();
        activeTilemap = floorTilemap;

        if (activeTilemap == null || tilePrefab == null) return;

        activeTilemap.CompressBounds();
        BoundsInt bounds = activeTilemap.cellBounds;

        for (int x = bounds.xMin; x < bounds.xMax; x++){
            for (int y = bounds.yMin; y < bounds.yMax; y++){
                Vector3Int cellPos = new Vector3Int(x, y, 0);
                if (!activeTilemap.HasTile(cellPos)) continue;

                Vector2Int gridPos = new Vector2Int(x, y);
                Vector3 worldPos = activeTilemap.GetCellCenterWorld(cellPos);

                Tile tile = Instantiate(tilePrefab, worldPos, Quaternion.identity, transform);
                tile.name = $"Tile ({x}, {y})";
                tile.Init(gridPos, GetSortOrder(gridPos));
                tiles.Add(gridPos, tile);
            }
        }
    }

    public void ClearGrid(){
        foreach (Tile tile in tiles.Values){
            if (tile != null){
                Destroy(tile.gameObject);
            }
        }
        tiles.Clear();
    }

    public Tile GetTile(Vector2Int pos){
        return tiles.TryGetValue(pos, out Tile tile) ? tile : null;
    }

    public bool HasTile(Vector2Int pos){
        return tiles.ContainsKey(pos);
    }

    public Vector3 GridToWorld(Vector2Int gridPos){
        if (activeTilemap != null){
            return activeTilemap.GetCellCenterWorld(new Vector3Int(gridPos.x, gridPos.y, 0));
        }

        float worldX = (gridPos.x - gridPos.y) * tileWidth * 0.5f;
        float worldY = (gridPos.x + gridPos.y) * tileHeight * 0.5f;
        return new Vector3(worldX, worldY, 0f);
    }

    public int GetSortOrder(Vector2Int gridPos){
        return -(gridPos.x + gridPos.y) * 10;
    }

    public int GetManhattanDistance(Vector2Int a, Vector2Int b){
        return Mathf.Abs(a.x - b.x) + Mathf.Abs(a.y - b.y);
    }

    public List<Tile> GetCardNeighbor(Vector2Int pos){
        List<Tile> neighbors = new List<Tile>(4);
        Vector2Int[] dirs = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };

        foreach (Vector2Int dir in dirs){
            if (tiles.TryGetValue(pos + dir, out Tile tile)){
                neighbors.Add(tile);
            }
        }
        return neighbors;
    }

    public void ClearAllColor(){
        foreach (Tile tile in tiles.Values){
            if (tile != null){
                tile.SetColor(TileColor.Normal);
            }
        }
    }

    public void ClearAllObstacles(){
        foreach (Tile tile in tiles.Values){
            if (tile != null){
                tile.SetObstacle(false);
            }
        }
    }
}