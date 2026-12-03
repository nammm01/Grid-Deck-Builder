using System;
using UnityEngine;

public enum EntityFaction
{
    Player,
    Enemy
}

public class Entity : MonoBehaviour
{
    [Header("stats")]
    [SerializeField] private string entityName;
    [SerializeField] private EntityFaction faction;
    [SerializeField] private int maxHP;

    [SerializeField] private GridManager gridManager;
    [SerializeField] private Vector2Int startGridPos;
    [SerializeField] private Vector3 visualOffset;
    [SerializeField] private float moveSpeed;

    public string UnitName => entityName;
    public EntityFaction Faction => faction;
    public int MaxHP => maxHP;
    public int CurrentHP { get; private set; }
    public int CurrentShield { get; private set; }
    public Vector2Int GridPos { get; private set; }
    public bool IsDead => CurrentHP <= 0;
    public float DeathDuration => entityAnimator != null ? entityAnimator.DeathDuration : 0f;

    public event Action OnStatsChanged;
    public event Action<Entity> OnEntityDied;

    private SpriteRenderer spriteRenderer;
    private EntityAnimator entityAnimator;
    private Vector3 targetWorldPos;

    private void Awake(){
        spriteRenderer = GetComponent<SpriteRenderer>();
        entityAnimator = GetComponent<EntityAnimator>();
        targetWorldPos = transform.position;
    }

    private void Start(){
        if (gridManager != null && CurrentHP == 0){
            Initialize(gridManager, startGridPos, maxHP);
        }
    }

    private void Update(){
        bool isMoving = Vector3.Distance(transform.position, targetWorldPos) > 0.001f;
        if (isMoving){
            transform.position = Vector3.MoveTowards(transform.position, targetWorldPos, moveSpeed * Time.deltaTime);
        }
        entityAnimator?.SetMoving(isMoving);
    }

    public void Initialize(GridManager grid, Vector2Int spawnPos, int startingHP){
        gridManager = grid;
        CurrentHP = Mathf.Clamp(startingHP, 1, maxHP);
        CurrentShield = 0;

        entityAnimator?.ResetState();
        PlaceAt(spawnPos, instant: true);
        OnStatsChanged?.Invoke();
    }

    public bool PlaceAt(Vector2Int newPos, bool instant = false){
        Tile targetTile = gridManager.GetTile(newPos);
        if (targetTile == null || (targetTile.isOccupied && targetTile.occupant != this)){
            return false;
        }

        Tile currentTile = gridManager.GetTile(GridPos);
        if (currentTile != null && currentTile.occupant == this){
            currentTile.occupant = null;
        }

        GridPos = newPos;
        targetTile.occupant = this;
        Vector3 nextWorldPos = gridManager.GridToWorld(newPos) + visualOffset;
        if (!instant){
            entityAnimator?.SetDirection(nextWorldPos - transform.position);
            AudioManager.Instance?.PlayMoveStep();
        }
        targetWorldPos = nextWorldPos;
        if (spriteRenderer != null){
            spriteRenderer.sortingOrder = gridManager.GetSortOrder(newPos) + 5;
        }
        if (instant){
            transform.position = targetWorldPos;
        }
        return true;
    }

    public void PlayAttackAnimation(Vector3 targetWorldPos){
        entityAnimator?.PlayBlow(targetWorldPos);
    }

    public virtual void TakeDamage(int rawDamage){
        if (IsDead || rawDamage <= 0) return;

        int remaining = rawDamage;

        if (CurrentShield > 0){
            int absorbed = Mathf.Min(CurrentShield, remaining);
            CurrentShield -= absorbed;
            remaining -= absorbed;
        }
        if (remaining > 0){
            CurrentHP = Mathf.Max(0, CurrentHP - remaining);
        }

        OnStatsChanged?.Invoke();
        if (CurrentHP <= 0){
            Die();
        }
    }

    public void AddShield(int amount){
        if (IsDead || amount <= 0) return;
        CurrentShield += amount;
        OnStatsChanged?.Invoke();
    }

    public void ResetShield(){
        if (CurrentShield == 0) return;
        CurrentShield = 0;
        OnStatsChanged?.Invoke();
    }

    public void Heal(int amount){
        if (IsDead || amount <= 0) return;
        CurrentHP = Mathf.Min(maxHP, CurrentHP + amount);
        OnStatsChanged?.Invoke();
    }

    protected virtual void Die(){
        Tile currentTile = gridManager.GetTile(GridPos);
        if (currentTile != null && currentTile.occupant == this){
            currentTile.occupant = null;
        }
        entityAnimator?.PlayDeath();
        AudioManager.Instance?.PlayEntityDeath();
        OnEntityDied?.Invoke(this);
    }
}