using UnityEngine;

public class Health : MonoBehaviour
{
    [Header("Health")]
    public int maxHealth = 100;
    public int startHealth = 0;
    public bool destroyOnDeath = true;

    [Header("Role")]
    public bool isPlayer = false;
    public bool isBoss = false;

    [SerializeField] private int currentHealth;

    // ✅ These two fix your UI compile errors
    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;
    public bool IsDead => currentHealth <= 0;

    void Awake()
    {
        currentHealth = (startHealth > 0) ? Mathf.Min(startHealth, maxHealth) : maxHealth;
    }

    public void TakeDamage(int amount)
    {
        if (IsDead) return;
        if (amount <= 0) return;

        // ✅ Boss cannot be damaged until WaveSpawner unlocks it
        if (isBoss && GameManager.Instance != null && !GameManager.Instance.bossCanBeDamaged)
            return;

        currentHealth = Mathf.Max(0, currentHealth - amount);

        if (currentHealth == 0)
            Die();
    }

    public void Heal(int amount)
    {
        if (IsDead) return;
        if (amount <= 0) return;

        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
    }

    void Die()
    {
        if (isPlayer)
        {
            if (GameManager.Instance != null) GameManager.Instance.ShowLose();
            return;
        }

        if (isBoss)
        {
            if (GameManager.Instance != null && GameManager.Instance.bossCanBeDamaged)
                GameManager.Instance.ShowWin();
        }

        if (destroyOnDeath)
            Destroy(gameObject);
    }
}
