using UnityEngine;

public class Character : MonoBehaviour
{
    [SerializeField] private string characterName;
    [SerializeField] private int maxHealth = 20;

    private int currentHealth;

    public string CharacterName => characterName;
    public int MaxHealth => maxHealth;
    public int CurrentHealth => currentHealth;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        if (damage <= 0 || IsDead())
            return;

        currentHealth = Mathf.Max(0, currentHealth - damage);

        Debug.Log(characterName + " HP: " + currentHealth);
    }

    public void Heal(int amount)
    {
        if (amount <= 0 || IsDead())
            return;

        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);

        Debug.Log(characterName + " HP: " + currentHealth);
    }

    public bool IsDead()
    {
        return currentHealth <= 0;
    }
}
