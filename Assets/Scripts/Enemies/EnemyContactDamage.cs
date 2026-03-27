using UnityEngine;

public class EnemyContactDamage : MonoBehaviour
{
    [SerializeField] int damagePerTick = 10;
    [SerializeField] float tickInterval = 1f;

    float nextDamageTime;

    void OnCollisionStay(Collision collision)
    {
        TryApplyDamage(collision.collider);
    }

    void OnTriggerStay(Collider other)
    {
        TryApplyDamage(other);
    }

    void TryApplyDamage(Collider other)
    {
        if (!GameController.GameIsPlaying || Time.time < nextDamageTime)
        {
            return;
        }

        PlayerHealth health = other.GetComponent<PlayerHealth>();

        if (health == null)
        {
            health = other.GetComponentInParent<PlayerHealth>();
        }

        if (health == null)
        {
            return;
        }

        nextDamageTime = Time.time + tickInterval;
        health.TakeDamage(damagePerTick);
    }
}
