using UnityEngine;

public class DamageDealer : MonoBehaviour
{
    [SerializeField] private float damageAmount = 10f;
    [SerializeField] private bool destroyOnHit = true;

    public float DamageAmount => damageAmount;

    private void ApplyDamage(GameObject target)
    {
        HealthSystem healthSystem = target.GetComponent<HealthSystem>();
        if (healthSystem == null) return;

        healthSystem.TakeDamage(damageAmount);

        if (destroyOnHit)
        {
            gameObject.SetActive(false);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        ApplyDamage(other.gameObject);
    }

    private void OnCollisionEnter(Collision collision)
    {
        ApplyDamage(collision.gameObject);
    }
}
