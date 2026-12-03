using UnityEngine;

public enum TileColor{
    Normal,
    Hover,
    Move,
    Target,
    Telegraph
}

public class Tile : MonoBehaviour
{
    [SerializeField] private Color normalColor;
    [SerializeField] private Color hoverColor;
    [SerializeField] private Color moveColor;
    [SerializeField] private Color targetColor;
    [SerializeField] private Color telegraphColor;

    public Vector2Int gridPos { get; private set; }
    public Entity occupant { get; set; }
    public bool isObstacle { get; private set; }
    public bool isOccupied => occupant != null || isObstacle;

    private SpriteRenderer spriteRenderer;

    private void Awake(){
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void Init(Vector2Int grdPos, int sortingOrder){
        gridPos = grdPos;
        spriteRenderer.sortingOrder = sortingOrder;
        SetColor(TileColor.Normal);
    }

    public void SetObstacle(bool value){
        isObstacle = value;
    }

    public void SetColor(TileColor state){
        if (spriteRenderer == null) return;

        switch (state){
            case TileColor.Normal:
                spriteRenderer.color = normalColor;
                break;
            case TileColor.Hover:
                spriteRenderer.color = hoverColor;
                break;
            case TileColor.Move:
                spriteRenderer.color = moveColor;
                break;
            case TileColor.Target:
                spriteRenderer.color = targetColor;
                break;
            case TileColor.Telegraph:
                spriteRenderer.color = telegraphColor;
                break;
        }
    }
}