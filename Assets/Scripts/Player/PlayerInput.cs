using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class PlayerInput : MonoBehaviour
{
    [SerializeField] private Camera mainCamera;
    [SerializeField] private GridManager gridManager;
    [SerializeField] private BattleManager battleManager;

    public CardInstance SelectedCard { get; private set; }
    public event Action<CardInstance> OnSelectedCardChanged;

    private void Awake(){
        if (mainCamera == null){
            mainCamera = Camera.main;
        }
    }

    private void Update(){
        if (battleManager.State != BattleState.PlayerTurn){
            gridManager.ClearAllColor();
            HighlightTelegraphs();
            return;
        }

        HandleHotkeys();
        HandleGridHoverAndClick();
    }

    public void SelectCard(CardInstance card){
        if (battleManager.State != BattleState.PlayerTurn) return;

        SelectedCard = (SelectedCard == card) ? null : card;
        OnSelectedCardChanged?.Invoke(SelectedCard);
    }

    public void ClearSelection(){
        if (SelectedCard == null) return;

        SelectedCard = null;
        OnSelectedCardChanged?.Invoke(null);
    }

    private void HandleHotkeys(){
        if (Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.Escape)){
            ClearSelection();
        }
        if (Input.GetKeyDown(KeyCode.Space)){
            ClearSelection();
            battleManager.EndPlayerTurn();
        }
    }

    private void HandleGridHoverAndClick(){
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()){
            RefreshHighlights(null);
            return;
        }

        Vector2 mouseWorldPos = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        RaycastHit2D hit = Physics2D.Raycast(mouseWorldPos, Vector2.zero);
        Tile hoveredTile = hit.collider != null ? hit.collider.GetComponent<Tile>() : null;

        RefreshHighlights(hoveredTile);

        if (hoveredTile == null || !Input.GetMouseButtonDown(0)) return;

        if (SelectedCard != null){
            if (battleManager.TryPlayCard(SelectedCard, hoveredTile.gridPos)){
                ClearSelection();
            }
        }
        else{
            battleManager.TryMovePlayer(hoveredTile.gridPos);
        }
    }

    private void RefreshHighlights(Tile hoveredTile){
        gridManager.ClearAllColor();
        HighlightTelegraphs();

        if (SelectedCard != null){
            for (int x = 0; x < gridManager.width; x++){
                for (int y = 0; y < gridManager.height; y++){
                    Vector2Int pos = new Vector2Int(x, y);
                    if (battleManager.CanPlayCardOnTile(SelectedCard, pos)){
                        gridManager.GetTile(pos).SetColor(TileColor.Target);
                    }
                }
            }

            if (hoveredTile != null && battleManager.CanPlayCardOnTile(SelectedCard, hoveredTile.gridPos)){
                hoveredTile.SetColor(TileColor.Hover);
            }
        }
        else{
            foreach (Tile neighbor in gridManager.GetCardNeighbor(battleManager.Player.GridPos)){
                if (battleManager.CanMoveTo(neighbor.gridPos)){
                    neighbor.SetColor(TileColor.Move);
                }
            }

            if (hoveredTile != null && battleManager.CanMoveTo(hoveredTile.gridPos)){
                hoveredTile.SetColor(TileColor.Hover);
            }
        }
    }

    private void HighlightTelegraphs(){
        foreach (Enemy enemy in battleManager.Enemies){
            if (enemy == null || enemy.IsDead || !enemy.HasIntent) continue;

            Tile targetTile = gridManager.GetTile(enemy.IntentTargetPos);
            if (targetTile != null){
                targetTile.SetColor(TileColor.Telegraph);
            }
        }
    }
}