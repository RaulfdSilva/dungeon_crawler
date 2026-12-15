using UnityEngine;

public class Character : MonoBehaviour
{
    [Header("Character Configuration")]
    [SerializeField] private CharacterData characterData;

    private int currentHealth;
    private int currentBlock;
    private int currentEnergy;

    public CharacterData Data => characterData;

    public string CharacterName => characterData.CharacterName;
    public int MaxHealth => characterData.MaxHealth;
    public int MaxEnergy => characterData.MaxEnergy;
    
    public int InitiativeModifier =>
        characterData.InitiativeModifier;

    public bool IsEnemy => characterData.IsEnemy;

    public int CurrentHealth => currentHealth;
    public int CurrentBlock => currentBlock;
    public int CurrentEnergy => currentEnergy;

    private void Awake()
    {
        if (characterData == null)
        {
            Debug.LogError(
                "Missing CharacterData: " + gameObject.name,
                this
            );

            return;
        }

        currentHealth = MaxHealth;
        currentBlock = 0;
        currentEnergy = 0;
    }

    public void StartTurn()
    {
        ClearBlock();
        RestoreEnergy();

        Debug.Log(
            CharacterName + " started its turn."
        );
    }

    public void RestoreEnergy()
    {
        currentEnergy = MaxEnergy;

        Debug.Log(
            CharacterName + " Energy: " + currentEnergy
        );
    }

    public bool HasCard(CardData card)
    {
        if (card == null || Data.StartingCards == null)
            return false;

        foreach (CardData availableCard in Data.StartingCards)
        {
            if (availableCard == card)
                return true;
        }

        return false;
    }

    public bool HasEnoughEnergy(int amount)
    {
        return amount >= 0 &&
               currentEnergy >= amount;
    }

    public bool SpendEnergy(int amount)
    {
        if (IsDead() || !HasEnoughEnergy(amount))
            return false;

        currentEnergy -= amount;

        Debug.Log(
            CharacterName + " Energy: " + currentEnergy
        );

        return true;
    }

    public void TakeDamage(int damage)
    {
        if (damage <= 0 || IsDead())
            return;

        int absorbedDamage = Mathf.Min(
            currentBlock, damage
        );

        currentBlock -= absorbedDamage;
        damage -= absorbedDamage;

        currentHealth = Mathf.Max(
            0, currentHealth - damage
        );

        Debug.Log(CharacterName + " HP: " + currentHealth);
        Debug.Log(CharacterName + " Block: " + currentBlock);
    }

    public void Heal(int amount)
    {
        if (amount <= 0 || IsDead())
            return;

        currentHealth = Mathf.Min(
            MaxHealth, currentHealth + amount
        );

        Debug.Log(CharacterName + " HP: " + currentHealth);
    }

    public void AddBlock(int amount)
    {
        if (amount <= 0 || IsDead())
            return;

        currentBlock += amount;

        Debug.Log(CharacterName + " Block: " + currentBlock);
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
