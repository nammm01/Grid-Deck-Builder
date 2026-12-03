using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public enum BattleState
{
    Inactive,
    PlayerTurn,
    EnemyTurn,
    Victory,
    Defeat
}

public class BattleManager : MonoBehaviour
{
    [SerializeField] private GridManager gridManager;
    [SerializeField] private DeckManager deckManager;
    [SerializeField] private Entity playerEntity;
    [SerializeField] private List<Enemy> enemies = new List<Enemy>();

    [SerializeField] private int maxEnergy = 4;
    [SerializeField] private int cardsDrawnPerTurn = 5;

    public BattleState State { get; private set; }
    public Entity Player => playerEntity;
    public IReadOnlyList<Enemy> Enemies => enemies;
    public int MaxEnergy => maxEnergy;
    public int CurrentEnergy { get; private set; }

    public event Action OnEnergyChanged;
    public event Action OnBattleStateChanged;
    public event Action OnTurnStarted;
    public event Action OnCardPlayed;

    private GameObject currentArena;
    private readonly List<GameObject> spawnedObstacles = new List<GameObject>();

    public void StartStage(StageData stage, int playerHP, List<CardInstance> masterDeck){
        if (currentArena != null){
            Destroy(currentArena);
        }

        if (stage.arenaPrefab != null){
            currentArena = Instantiate(stage.arenaPrefab, Vector3.zero, Quaternion.identity);
            Tilemap floorTilemap = FindFloorTilemap(currentArena);
            if (floorTilemap != null){
                gridManager.BuildGridFromTilemap(floorTilemap);
            }
        }

        gridManager.ClearAllColor();
        gridManager.ClearAllObstacles();

        for (int i = spawnedObstacles.Count - 1; i >= 0; i--){
            if (spawnedObstacles[i] != null){
                Destroy(spawnedObstacles[i]);
            }
        }
        spawnedObstacles.Clear();

        for (int i = enemies.Count - 1; i >= 0; i--){
            if (enemies[i] != null){
                Destroy(enemies[i].gameObject);
            }
        }
        enemies.Clear();

        foreach (ObstacleSpawnData entry in stage.obstacles){
            Tile tile = gridManager.GetTile(entry.spawnPos);
            if (tile == null || entry.obstaclePrefab == null) continue;

            tile.SetObstacle(true);
            GameObject obs = Instantiate(entry.obstaclePrefab, gridManager.GridToWorld(entry.spawnPos), Quaternion.identity);
            SpriteRenderer sr = obs.GetComponentInChildren<SpriteRenderer>();
            if (sr != null){
                sr.sortingOrder = gridManager.GetSortOrder(entry.spawnPos) + 5;
            }
            spawnedObstacles.Add(obs);
        }

        playerEntity.OnEntityDied -= HandleEntityDied;
        playerEntity.gameObject.SetActive(true);
        playerEntity.Initialize(gridManager, stage.playerSpawnPos, playerHP);
        playerEntity.OnEntityDied += HandleEntityDied;

        foreach (EnemySpawnData entry in stage.enemies){
            Enemy enemy = Instantiate(entry.enemyPrefab);
            enemy.Initialize(gridManager, entry.spawnPos, enemy.MaxHP);
            enemy.PrepareIntent(playerEntity, gridManager);
            enemy.OnEntityDied += HandleEntityDied;
            enemies.Add(enemy);
        }

        deckManager.InitializeDeck(masterDeck);
        State = BattleState.PlayerTurn;
        StartPlayerTurn();
    }

    public void StartPlayerTurn(){
        if (State == BattleState.Victory || State == BattleState.Defeat) return;

        State = BattleState.PlayerTurn;
        OnBattleStateChanged?.Invoke();
        OnTurnStarted?.Invoke();

        playerEntity.ResetShield();
        CurrentEnergy = maxEnergy;

        deckManager.DrawCards(cardsDrawnPerTurn);
        OnEnergyChanged?.Invoke();
    }

    public bool CanMoveTo(Vector2Int targetPos){
        if (State != BattleState.PlayerTurn) return false;
        if (CurrentEnergy < 1) return false;
        if (gridManager.GetManhattanDistance(playerEntity.GridPos, targetPos) != 1) return false;

        Tile tile = gridManager.GetTile(targetPos);
        return tile != null && !tile.isOccupied;
    }

    public bool TryMovePlayer(Vector2Int targetPos){
        if (!CanMoveTo(targetPos)) return false;

        CurrentEnergy--;
        playerEntity.PlaceAt(targetPos);
        OnEnergyChanged?.Invoke();
        return true;
    }

    public bool CanPlayCardOnTile(CardInstance card, Vector2Int targetPos){
        if (State != BattleState.PlayerTurn || card == null) return false;
        if (CurrentEnergy < card.Cost) return false;

        Tile tile = gridManager.GetTile(targetPos);
        if (tile == null) return false;

        if (card.TargetType == CardTargetType.Self){
            return targetPos == playerEntity.GridPos;
        }

        int dist = gridManager.GetManhattanDistance(playerEntity.GridPos, targetPos);
        return dist <= card.Range && tile.occupant != null && tile.occupant.Faction == EntityFaction.Enemy;
    }

    public bool TryPlayCard(CardInstance card, Vector2Int targetPos){
        if (!CanPlayCardOnTile(card, targetPos)) return false;

        CurrentEnergy -= card.Cost;

        AudioManager.Instance?.PlayCardPlay();
        ResolveCardEffect(card, targetPos);
        deckManager.DiscardCard(card);
        OnEnergyChanged?.Invoke();
        OnCardPlayed?.Invoke();
        return true;
    }

    private void ResolveCardEffect(CardInstance card, Vector2Int targetPos){
        Entity targetUnit = gridManager.GetTile(targetPos).occupant;

        switch (card.EffectType){
            case CardEffectType.Strike:
                AudioManager.Instance?.PlayAttackStrike();
                playerEntity.PlayAttackAnimation(targetUnit.transform.position);
                targetUnit.TakeDamage(card.Value);
                break;

            case CardEffectType.Defend:
                AudioManager.Instance?.PlayShieldDefend();
                playerEntity.AddShield(card.Value);
                break;

            case CardEffectType.Shove:
                AudioManager.Instance?.PlayAttackShove();
                playerEntity.PlayAttackAnimation(targetUnit.transform.position);
                targetUnit.TakeDamage(card.Value);
                if (!targetUnit.IsDead){
                    Vector2Int pushDir = GetCardinalStep(playerEntity.GridPos, targetUnit.GridPos);
                    targetUnit.PlaceAt(targetUnit.GridPos + pushDir);
                }
                break;
        }
    }

    private Vector2Int GetCardinalStep(Vector2Int from, Vector2Int to){
        Vector2Int diff = to - from;
        if (Mathf.Abs(diff.x) >= Mathf.Abs(diff.y)){
            return new Vector2Int(diff.x > 0 ? 1 : -1, 0);
        }
        return new Vector2Int(0, diff.y > 0 ? 1 : -1);
    }

    public void EndPlayerTurn(){
        if (State != BattleState.PlayerTurn) return;

        deckManager.DiscardHand();
        StartCoroutine(EnemyTurnRoutine());
    }

    private IEnumerator EnemyTurnRoutine(){
        State = BattleState.EnemyTurn;
        OnBattleStateChanged?.Invoke();

        yield return new WaitForSeconds(0.3f);

        for (int i = enemies.Count - 1; i >= 0; i--){
            Enemy enemy = enemies[i];
            if (enemy == null || enemy.IsDead) continue;

            enemy.ResetShield();
            enemy.ExecuteTurn(playerEntity, gridManager);

            yield return new WaitForSeconds(0.4f);

            if (State == BattleState.Defeat) yield break;
        }

        StartPlayerTurn();
    }

    private void HandleEntityDied(Entity deadUnit){
        StartCoroutine(DeactivateAfterDeath(deadUnit));
        if (deadUnit == playerEntity){
            State = BattleState.Defeat;
            OnBattleStateChanged?.Invoke();
            return;
        }

        if (deadUnit is Enemy enemy){
            enemies.Remove(enemy);
            if (enemies.Count == 0){
                State = BattleState.Victory;
                OnBattleStateChanged?.Invoke();
            }
        }
    }

    private IEnumerator DeactivateAfterDeath(Entity deadUnit){
        if (deadUnit.DeathDuration > 0f){
            yield return new WaitForSeconds(deadUnit.DeathDuration);
        }
        if (deadUnit != null && deadUnit.IsDead){
            deadUnit.gameObject.SetActive(false);
        }
    }

    private Tilemap FindFloorTilemap(GameObject arena){
        Tilemap[] tilemaps = arena.GetComponentsInChildren<Tilemap>();
        foreach (Tilemap tm in tilemaps){
            if (tm.name.Contains("Floor")){
                return tm;
            }
        }
        return tilemaps.Length > 0 ? tilemaps[0] : null;
    }
}