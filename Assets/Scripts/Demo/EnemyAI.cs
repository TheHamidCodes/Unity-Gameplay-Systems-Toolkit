using UnityEngine;

/// <summary>
/// Enemy that chases the player, deals damage on contact, and jumps randomly.
/// </summary>
[RequireComponent(typeof(HealthSystem))]
[RequireComponent(typeof(Rigidbody))]
public class EnemyAI : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 2.5f;
    [SerializeField] private float rotationSpeed = 8f;

    [Header("Jump")]
    [SerializeField] private float jumpForce = 5f;
    [SerializeField] private float jumpIntervalMin = 1.5f;
    [SerializeField] private float jumpIntervalMax = 4f;

    [Header("Combat")]
    [SerializeField] private float damage = 10f;
    [SerializeField] private float attackRange = 1.2f;
    [SerializeField] private float attackCooldown = 1f;

    private Transform player;
    private HealthSystem enemyHealth;
    private Rigidbody rb;
    private float attackTimer;
    private float jumpTimer;
    private Vector3 moveDir;
    private Vector3 wanderTarget;
    private float wanderTimer;

    [Header("Wander")]
    [SerializeField] private float wanderRadius = 5f;
    [SerializeField] private float wanderInterval = 3f;
    [SerializeField] private float chaseDistance = 12f;

    private void Awake()
    {
        enemyHealth = GetComponent<HealthSystem>();
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
    }

    private void OnEnable()
    {
        attackTimer = 0f;
        moveDir = Vector3.zero;
        jumpTimer = Random.Range(jumpIntervalMin, jumpIntervalMax);
        wanderTimer = 0f;
        wanderTarget = transform.position;
    }

    public void SetTarget(Transform target)
    {
        player = target;
    }

    private void Update()
    {
        if (player == null || enemyHealth.IsDead) { moveDir = Vector3.zero; return; }

        Vector3 toPlayer = player.position - transform.position;
        toPlayer.y = 0f;
        float dist = toPlayer.magnitude;

        if (dist <= chaseDistance)
        {
            // Chase player
            if (dist > 0.1f)
            {
                Quaternion targetRot = Quaternion.LookRotation(toPlayer.normalized);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, rotationSpeed * Time.deltaTime);
            }
            moveDir = dist > attackRange ? toPlayer.normalized : Vector3.zero;
        }
        else
        {
            // Wander randomly
            wanderTimer -= Time.deltaTime;
            if (wanderTimer <= 0f)
            {
                Vector2 r = Random.insideUnitCircle * wanderRadius;
                wanderTarget = transform.position + new Vector3(r.x, 0f, r.y);
                wanderTimer = wanderInterval;
            }
            Vector3 toWander = wanderTarget - transform.position;
            toWander.y = 0f;
            if (toWander.magnitude > 0.5f)
            {
                Quaternion targetRot = Quaternion.LookRotation(toWander.normalized);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, rotationSpeed * Time.deltaTime);
                moveDir = toWander.normalized;
            }
            else moveDir = Vector3.zero;
        }

        // Random jump
        jumpTimer -= Time.deltaTime;
        if (jumpTimer <= 0f)
        {
            bool isGrounded = Physics.CheckSphere(transform.position + Vector3.up * 0.1f, 0.4f,
                ~0, QueryTriggerInteraction.Ignore);
            if (isGrounded)
                rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            jumpTimer = Random.Range(jumpIntervalMin, jumpIntervalMax);
        }

        // Attack on proximity
        attackTimer -= Time.deltaTime;
        if (dist <= attackRange && attackTimer <= 0f)
        {
            HealthSystem playerHealth = player.GetComponent<HealthSystem>();
            if (playerHealth != null && !playerHealth.IsDead)
            {
                playerHealth.TakeDamage(damage);
                attackTimer = attackCooldown;
            }
        }
    }

    private void FixedUpdate()
    {
        if (enemyHealth.IsDead) return;
        Vector3 vel = moveDir * moveSpeed;
        vel.y = rb.velocity.y;
        rb.velocity = vel;
    }
}
