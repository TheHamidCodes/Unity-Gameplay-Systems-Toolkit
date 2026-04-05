using UnityEngine;

/// <summary>
/// Third-person player controller. WASD to move, Space to jump, Left Click to attack.
/// </summary>
[RequireComponent(typeof(HealthSystem))]
[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float rotationSpeed = 10f;

    [Header("Jump")]
    [SerializeField] private float jumpForce = 6f;
    [SerializeField] private LayerMask groundMask = ~0;

    [Header("Attack")]
    [SerializeField] private float attackDamage = 25f;
    [SerializeField] private float attackRange = 2.5f;
    [SerializeField] private float attackCooldown = 0.5f;
    [SerializeField] private GameDemo gameDemo;
    [SerializeField] private WeaponHolder weaponHolder;
    [SerializeField] private InventorySystem inventorySystem;
    [SerializeField] private Item swordItem;

    [Header("Healing")]
    [SerializeField] private float healAmount = 20f;
    [SerializeField] private KeyCode healKey = KeyCode.H;

    [Header("Camera")]
    [SerializeField] private Transform cameraTransform;

    private HealthSystem healthSystem;
    private Rigidbody rb;
    private bool isDead;
    private Vector3 moveDir;
    private bool isGrounded;
    private float attackTimer;
    private int jumpCount;
    private const int maxJumps = 2;
    private float groundedTimer; // how long we've been grounded

    private void Awake()
    {
        healthSystem = GetComponent<HealthSystem>();
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        rb.isKinematic = false;

        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;
    }

    private void Start()
    {
        healthSystem.OnDeath.AddListener(OnDeath);
    }

    private void Update()
    {
        if (isDead) { moveDir = Vector3.zero; return; }

        // Ground check — jumpCount resets only after 0.15s on ground (prevents same-frame reset)
        isGrounded = Physics.CheckSphere(
            transform.position + Vector3.up * 0.1f, 0.4f, groundMask, QueryTriggerInteraction.Ignore);

        if (isGrounded)
        {
            groundedTimer += Time.deltaTime;
            if (groundedTimer >= 0.15f)
                jumpCount = 0;
        }
        else
        {
            groundedTimer = 0f;
        }


        // Movement
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        Vector3 camForward = cameraTransform != null
            ? Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized
            : Vector3.forward;
        Vector3 camRight = cameraTransform != null
            ? Vector3.ProjectOnPlane(cameraTransform.right, Vector3.up).normalized
            : Vector3.right;

        moveDir = (camForward * v + camRight * h).normalized;

        if (moveDir != Vector3.zero)
        {
            Quaternion targetRot = Quaternion.LookRotation(moveDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, rotationSpeed * Time.deltaTime);
        }

        // Jump — max 2 (double jump), resets only after landing
        if (Input.GetKeyDown(KeyCode.Space) && jumpCount < maxJumps)
        {
            rb.velocity = new Vector3(rb.velocity.x, 0f, rb.velocity.z);
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            jumpCount++;
            groundedTimer = 0f; // prevent immediate reset on landing detection
        }

        // Attack — Left Mouse Button (requires sword in inventory)
        attackTimer -= Time.deltaTime;
        if (Input.GetMouseButtonDown(0) && attackTimer <= 0f)
        {
            if (inventorySystem != null && swordItem != null && inventorySystem.HasItem(swordItem))
            {
                Attack();
                attackTimer = attackCooldown;
            }
        }

        // Heal
        if (Input.GetKeyDown(healKey))
            healthSystem.Heal(healAmount);
    }

    private void Attack()
    {
        if (weaponHolder != null) weaponHolder.PlaySwing();

        Collider[] hits = Physics.OverlapSphere(transform.position, attackRange);
        foreach (var hit in hits)
        {
            if (hit.gameObject == gameObject) continue;
            HealthSystem enemyHealth = hit.GetComponent<HealthSystem>();
            if (enemyHealth == null || enemyHealth.IsDead) continue;

            // Only hit enemies (not player itself)
            if (hit.GetComponent<EnemyAI>() == null) continue;

            enemyHealth.TakeDamage(attackDamage);

            // Score for kill
            if (enemyHealth.IsDead && gameDemo != null)
                gameDemo.OnEnemyKilled();
        }
    }

    private void FixedUpdate()
    {
        if (isDead) return;
        Vector3 vel = moveDir * moveSpeed;
        vel.y = rb.velocity.y;
        rb.velocity = vel;
    }

    private void OnDeath()
    {
        isDead = true;
        rb.velocity = Vector3.zero;
    }
}
