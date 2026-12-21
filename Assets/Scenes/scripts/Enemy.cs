using UnityEngine;
using UnityEngine.AI;

public enum EnemyState { Chasing, Dead }

public class Enemy : MonoBehaviour
{
    public static int AliveCount;

    [SerializeField] private int maxHealth = 30;
    [SerializeField] private float speed = 3.5f;
    [SerializeField] private int points = 10;
    [SerializeField] private Animator animator;
    [SerializeField] private GameObject[] drops;
    [SerializeField] private float dropChance = 0.4f;
    [SerializeField] private GameObject hitEffect;

    private NavMeshAgent agent;
    private Transform player;
    private int health;
    private EnemyState state = EnemyState.Chasing;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.speed = speed;
        health = maxHealth;
        AliveCount++;
    }

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
        switch (state)
        {
            case EnemyState.Chasing:
                if (agent.isOnNavMesh)
                    agent.SetDestination(player.position);
                break;

            case EnemyState.Dead:
                break;
        }
    }

    public bool IsDead()
    {
        return state == EnemyState.Dead;
    }

    public void AddSpeed(float extra)
    {
        agent.speed += extra;
    }

    public void TakeDamage(int amount)
    {
        if (state == EnemyState.Dead)
            return;

        health -= amount;

        if (hitEffect != null)
            Instantiate(hitEffect, transform.position + Vector3.up, Quaternion.identity);

        if (health <= 0)
            Die();
    }

    void Die()
    {
        state = EnemyState.Dead;
        AliveCount--;
        agent.enabled = false;

        if (animator != null)
            animator.SetTrigger("Die");

        GameController.Instance.AddKill(points);
        Drop();

        Destroy(gameObject, 4f);
    }

    void Drop()
    {
        if (drops.Length == 0 || Random.value > dropChance)
            return;

        GameObject item = drops[Random.Range(0, drops.Length)];
        Instantiate(item, transform.position + Vector3.up * 0.5f, Quaternion.identity);
    }
}