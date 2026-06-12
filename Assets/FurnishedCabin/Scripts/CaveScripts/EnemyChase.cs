using UnityEngine;
using UnityEngine.AI;

public class EnemyChase : MonoBehaviour
{
    public NavMeshAgent agent;
    public Transform destinationPoint;      // Assign in Inspector
    public GameObject coinsToReveal;        // Assign HiddenCoins parent here

    // Health System
    public int maxHealth = 300;
    private int currentHealth;
    private bool isDead = false;

    private Animator animator;
    private bool hasStartedMoving = false;

    public GameObject bloodSprayPrefab;

    public MiniGun linkedMinigun; // ✅ Assign turret1 in Inspector

    void Start()
    {
        if (agent == null)
            agent = GetComponent<NavMeshAgent>();

        animator = GetComponent<Animator>();

        if (coinsToReveal != null)
            coinsToReveal.SetActive(false);

        currentHealth = maxHealth;
        if (UIManager.Instance != null)
        {
            UIManager.Instance.SetEnemyHealthBar(currentHealth, maxHealth);
            UIManager.Instance.ShowEnemyHealthBar(false);
        }
    }

    void Update()
    {
        if (hasStartedMoving && destinationPoint != null && agent.enabled && !isDead)
        {
            agent.SetDestination(destinationPoint.position);
        }
    }

    public void StartNPCMove()
    {
        if (isDead || hasStartedMoving) return;

        agent.isStopped = false;
        agent.SetDestination(destinationPoint.position);
        if (animator != null)
            animator.speed = 1f;
        hasStartedMoving = true;
        StartCoroutine(RevealCoinsAfterDelay());
    }

    private System.Collections.IEnumerator RevealCoinsAfterDelay()
    {
        yield return new WaitForSeconds(5f);
        if (coinsToReveal != null)
            coinsToReveal.SetActive(true);
    }

    public void TakeDamage(int damage, Vector3 hitPoint, Vector3 hitNormal)
    {
        if (isDead) return;
        currentHealth -= damage;
        if (currentHealth < 0) currentHealth = 0;

        if (UIManager.Instance != null)
        {
            UIManager.Instance.SetEnemyHealthBar(currentHealth, maxHealth);
            UIManager.Instance.ShowEnemyHealthBar(true);
        }

        if (bloodSprayPrefab != null)
        {
            GameObject fx = Instantiate(
                bloodSprayPrefab,
                hitPoint,
                Quaternion.LookRotation(hitNormal)
            );
            fx.transform.SetParent(transform, true);
            foreach (var ps in fx.GetComponentsInChildren<ParticleSystem>())
                ps.Play();
            Destroy(fx, 2f);
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        isDead = true;
        agent.isStopped = true;

        foreach (var ps in GetComponentsInChildren<ParticleSystem>())
        {
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        if (animator != null)
            animator.SetBool("Die", true);

        if (linkedMinigun != null)
            linkedMinigun.StopShooting();

        if (GameManager.Instance != null)
            GameManager.Instance.bossIsDead = true;

        if (UIManager.Instance != null)
            UIManager.Instance.ShowEnemyHealthBar(false);
    }

    // ✅ NEW: Reset method for dialog triggers
    public void ResetEnemy()
    {
        currentHealth = maxHealth;
        isDead = false;
        hasStartedMoving = false;

        if (UIManager.Instance != null)
        {
            UIManager.Instance.SetEnemyHealthBar(currentHealth, maxHealth);
            UIManager.Instance.ShowEnemyHealthBar(false);
        }

        if (animator != null)
            animator.SetBool("Die", false);

        if (linkedMinigun != null)
            linkedMinigun.StopShooting();
    }
}
