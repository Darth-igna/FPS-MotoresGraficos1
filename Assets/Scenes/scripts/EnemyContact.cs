using UnityEngine;

public class EnemyContact : MonoBehaviour
{
    [SerializeField] private int damage = 10;
    [SerializeField] private float cooldown = 1f;

    private Enemy enemy;
    private float nextHit;

    void Start()
    {
        enemy = GetComponentInParent<Enemy>();
        GetComponent<Rigidbody>().sleepThreshold = 0f;
    }

    void OnTriggerStay(Collider other)
    {
        if (enemy.IsDead() || !other.CompareTag("Player"))
            return;

        if (Time.time < nextHit)
            return;

        other.GetComponentInParent<PlayerHealth>().TakeDamage(damage);
        nextHit = Time.time + cooldown;
    }
}