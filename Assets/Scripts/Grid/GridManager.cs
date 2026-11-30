using UnityEngine;
using System.Collections.Generic;

public class GridManager : MonoBehaviour
{
    public int width;
    public int height;
    public float tileWidth;
    public float tileHeight;
    public Tile tilePrefab;

    private Tile[,] tiles;
    private static readonly Vector2Int[] cardDir = {
        Vector2Int.up,
        Vector2Int.down,
        Vector2Int.left,
        Vector2Int.right
    };

    private void Awake() {
        GenerateGrid();
    }

    public void GenerateGrid(){
        tiles = new Tile[width, height];

        for (int x = 0; x < width; x++){
            for (int y = 0; y < height; y++){
                Vector2Int pos = new Vector2Int(x, y);
                Tile tile = Instantiate(tilePrefab, GridToWorld(pos), Quaternion.identity, transform);
                tile.name = $"Tile_{x}_{y}";

                int sortingOrder = GetSortOrder(pos);
                tile.Init(pos, sortingOrder);

                tiles[x, y] = tile;
            }
        }
    }

    public bool IsValidPos(Vector2Int pos){
        return pos.x >= 0 && pos.x < width && pos.y >= 0 && pos.y < height;
    }

    public Tile GetTile(Vector2Int pos){
        return IsValidPos(pos) ? tiles[pos.x, pos.y] : null;
    }

    public Vector3 GridToWorld(Vector2Int pos){
        float halfW = tileWidth * 0.5f;
        float halfH = tileHeight * 0.5f;

        float centerOffsetX = ((width - 1) - (height - 1)) * 0.5f * halfW;
        float centerOffsetY = ((width - 1) + (height - 1)) * 0.5f * halfH;

        float isoX = (pos.x - pos.y) * halfW - centerOffsetX;
        float isoY = (pos.x + pos.y) * halfH - centerOffsetY;

        return transform.position + new Vector3(isoX, isoY, 0f);
    }

    public int GetSortOrder(Vector2Int pos){
        return ((width + height) - (pos.x + pos.y)) * 10;
    }

    public int GetManhattanDistance(Vector2Int a, Vector2Int b){
        return Mathf.Abs(a.x - b.x) + Mathf.Abs(a.y - b.y);
    }

    public List<Tile> GetCardNeighbor(Vector2Int pos){
        List<Tile> neighbors = new List<Tile>(4);

        foreach (Vector2Int dir in cardDir){
            Tile neighbor = GetTile(pos + dir);
            if (neighbor != null){
                neighbors.Add(neighbor);
            }
        }
        return neighbors;
    }

    public void ClearAllColor(){
        if (tiles == null) return;

        for (int x = 0; x < width; x++){
            for (int y = 0; y < height; y++){
                tiles[x, y].SetColor(TileColor.Normal);
            }
        }
    }
}