using System.Collections.Generic;
using UnityEngine;

public class Enemy : Entity
{
    [SerializeField] private int attackDamage = 5;
    [SerializeField] private int attackRange = 1;

    public int AttackDamage => attackDamage;
    public int AttackRange => attackRange;

    public void ExecuteTurn(Entity targetPlayer, GridManager grid){
        if (IsDead || targetPlayer == null || targetPlayer.IsDead) return;
        int dist = grid.GetManhattanDistance(GridPos, targetPlayer.GridPos);
        if (dist > attackRange){
            Tile nextTile = GetClosestNeighborTile(targetPlayer.GridPos, grid);
            if (nextTile != null){
                PlaceAt(nextTile.gridPos);
            }
        }

        if (grid.GetManhattanDistance(GridPos, targetPlayer.GridPos) <= attackRange){
            targetPlayer.TakeDamage(attackDamage);
        }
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