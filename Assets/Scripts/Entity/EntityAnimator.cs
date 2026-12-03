using UnityEngine;

public class EntityAnimator : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private bool defaultFacingNorth = true;
    [SerializeField] private bool defaultFlipX;
    [SerializeField] private float blowDuration = 0.4f;
    [SerializeField] private float deathDuration = 0.6f;

    public float DeathDuration => deathDuration;

    private static readonly int IdleSouthHash = Animator.StringToHash("Idle_South");
    private static readonly int IdleNorthHash = Animator.StringToHash("Idle_North");
    private static readonly int WalkSouthHash = Animator.StringToHash("Walk_South");
    private static readonly int WalkNorthHash = Animator.StringToHash("Walk_North");
    private static readonly int BlowSouthHash = Animator.StringToHash("Blow_South");
    private static readonly int BlowNorthHash = Animator.StringToHash("Blow_North");
    private static readonly int DeathHash = Animator.StringToHash("Death");

    private bool isFacingNorth;
    private bool isMoving;
    private bool isDead;
    private float actionTimer;
    private int currentStateHash;

    private void Awake(){
        if (animator == null){
            animator = GetComponent<Animator>();
        }
        if (spriteRenderer == null){
            spriteRenderer = GetComponent<SpriteRenderer>();
        }
        isFacingNorth = defaultFacingNorth;
        if (spriteRenderer != null){
            spriteRenderer.flipX = defaultFlipX;
        }
    }

    private void Update(){
        if (isDead || actionTimer <= 0f) return;

        actionTimer -= Time.deltaTime;
        if (actionTimer <= 0f){
            PlayLocomotion();
        }
    }

    public void ResetState(){
        isDead = false;
        isMoving = false;
        isFacingNorth = defaultFacingNorth;
        actionTimer = 0f;
        currentStateHash = 0;

        if (spriteRenderer != null){
            spriteRenderer.flipX = defaultFlipX;
        }

        PlayState(isFacingNorth ? IdleNorthHash : IdleSouthHash, forceRestart: true);
    }

    public void SetDirection(Vector3 worldDelta){
        if (isDead || worldDelta.sqrMagnitude < 0.0001f) return;

        isFacingNorth = worldDelta.y > 0.01f;

        if (spriteRenderer != null){
            spriteRenderer.flipX = isFacingNorth ? worldDelta.x > 0.01f : worldDelta.x < -0.01f;
        }

        if (actionTimer <= 0f){
            PlayLocomotion();
        }
    }

    public void SetMoving(bool moving){
        if (isDead || isMoving == moving) return;

        isMoving = moving;
        if (actionTimer <= 0f){
            PlayLocomotion();
        }
    }

    public void PlayBlow(Vector3 targetWorldPos){
        if (isDead) return;

        Vector3 delta = targetWorldPos - transform.position;
        if (delta.sqrMagnitude >= 0.0001f){
            isFacingNorth = delta.y > 0.01f;
            if (spriteRenderer != null){
                spriteRenderer.flipX = isFacingNorth ? delta.x > 0.01f : delta.x < -0.01f;
            }
        }

        actionTimer = blowDuration;
        PlayState(isFacingNorth ? BlowNorthHash : BlowSouthHash, forceRestart: true);
    }

    public void PlayDeath(){
        if (isDead) return;

        isDead = true;
        isMoving = false;
        actionTimer = 0f;
        PlayState(DeathHash, forceRestart: true);
    }

    private void PlayLocomotion(){
        int hash = isMoving
            ? (isFacingNorth ? WalkNorthHash : WalkSouthHash)
            : (isFacingNorth ? IdleNorthHash : IdleSouthHash);
        PlayState(hash, forceRestart: false);
    }

    private void PlayState(int stateHash, bool forceRestart){
        if (animator == null || animator.runtimeAnimatorController == null) return;
        if (!forceRestart && currentStateHash == stateHash) return;

        currentStateHash = stateHash;
        animator.Play(stateHash, 0, 0f);
    }
}
