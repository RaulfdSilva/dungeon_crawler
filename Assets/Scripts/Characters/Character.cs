using UnityEngine;

public class Character : MonoBehaviour
{
    [SerializeField] private string characterName;
    [SerializeField] private int maxHealth = 20;

    private int currentHealth;
    private int currentBlock;

    public string CharacterName => characterName;
    public int MaxHealth => maxHealth;
    public int CurrentHealth => currentHealth;
    public int CurrentBlock => currentBlock;

    private void Awake()
    {
        currentHealth = maxHealth;
        currentBlock = 0;
    }

    public void TakeDamage(int damage)
    {
        if (damage <= 0 || IsDead())
            return;

        int absorbedDamage = Mathf.Min(currentBlock, damage);

        currentBlock -= absorbedDamage;
        damage -= absorbedDamage;

        currentHealth = Mathf.Max(0, currentHealth - damage);

        Debug.Log(characterName + " HP: " + currentHealth);
        Debug.Log(characterName + " Block: " + currentBlock);
    }

    public void Heal(int amount)
    {
        if (amount <= 0 || IsDead())
            return;

        currentHealth = Mathf.Min(
            maxHealth, currentHealth + amount
        );

        Debug.Log(characterName + " HP: " + currentHealth);
    }

    public void AddBlock(int amount)
    {
        if (amount <= 0 || IsDead())
            return;

        currentBlock += amount;

        Debug.Log(characterName + " Block: " + currentBlock);
    }

    public void ClearBlock()
    {
        currentBlock = 0;
    }

    public bool IsDead()
    {
        return currentHealth <= 0;
    }
}
