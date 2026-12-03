using System.Collections.Generic;
using UnityEngine;

public class Enemy : Entity
{
    [SerializeField] private int attackDamage = 5;
    [SerializeField] private int attackRange = 1;

    public bool HasIntent { get; private set; }
    public Vector2Int IntentTargetPos => GridPos + intentOffset;

    private Vector2Int intentOffset;

    public void PrepareIntent(Entity targetPlayer, GridManager grid){
        if (IsDead || targetPlayer == null || targetPlayer.IsDead){
            HasIntent = false;
            return;
        }

        if (grid.GetManhattanDistance(GridPos, targetPlayer.GridPos) <= attackRange){
            HasIntent = true;
            intentOffset = targetPlayer.GridPos - GridPos;
        }
        else{
            HasIntent = false;
        }
    }

    public void ExecuteTurn(Entity targetPlayer, GridManager grid){
        if (IsDead || targetPlayer == null || targetPlayer.IsDead) return;
        if (HasIntent){
            Tile targetTile = grid.GetTile(IntentTargetPos);
            if (targetTile != null && targetTile.isOccupied && targetTile.occupant == targetPlayer){
                PlayAttackAnimation(targetPlayer.transform.position);
                targetPlayer.TakeDamage(attackDamage);
            }
            HasIntent = false;
        }

        if (grid.GetManhattanDistance(GridPos, targetPlayer.GridPos) > attackRange){
            Tile nextTile = GetClosestNeighborTile(targetPlayer.GridPos, grid);
            if (nextTile != null){
                PlaceAt(nextTile.gridPos);
            }
        }

        PrepareIntent(targetPlayer, grid);
    }

    private Tile GetClosestNeighborTile(Vector2Int targetPos, GridManager grid){
        List<Tile> neighbors = grid.GetCardNeighbor(GridPos);
        Tile nextTile = null;
        int bestDist = grid.GetManhattanDistance(GridPos, targetPos);

        foreach (Tile tile in neighbors){
            if (tile.isOccupied) continue;

            int dist = grid.GetManhattanDistance(tile.gridPos, targetPos);
            if (dist < bestDist){
                bestDist = dist;
                nextTile = tile;
            }
        }
        return nextTile;
    }
}