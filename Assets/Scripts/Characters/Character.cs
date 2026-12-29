using System.Collections.Generic;
using UnityEngine;

public class Character : MonoBehaviour
{
    [Header("Character Configuration")]
    [SerializeField] private CharacterData characterData;

    private int currentHealth;
    private int currentEnergy;
    private int persistentBlock;

    private class TemporaryDefense
    {
        public Character Source;
        public int Amount;
    }

    private readonly List<TemporaryDefense> temporaryDefenses =
        new List<TemporaryDefense>();

    // CHARACTER PROPERTIES

    public CharacterData Data => characterData;

    public string CharacterName =>
        characterData.CharacterName;

    public int MaxHealth =>
        characterData.MaxHealth;

    public int MaxEnergy =>
        characterData.MaxEnergy;

    public int InitiativeModifier =>
        characterData.InitiativeModifier;

    public bool IsEnemy =>
        characterData.IsEnemy;

    public int CurrentHealth => currentHealth;

    public int CurrentEnergy => currentEnergy;

    public int PersistentBlock => persistentBlock;

    public int TemporaryBlock
    {
        get
        {
            int total = 0;

            foreach (TemporaryDefense defense in temporaryDefenses)
            {
                total += defense.Amount;
            }

            return total;
        }
    }

    public int CurrentBlock =>
        TemporaryBlock + PersistentBlock;

    // INITIALIZATION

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
        currentEnergy = 0;

        ClearBlock();
    }

    // TURN SYSTEM

    public void StartTurn()
    {
        RestoreEnergy();

        Debug.Log(
            CharacterName + " started its turn."
        );
    }

    // ENERGY SYSTEM

    public void RestoreEnergy()
    {
        currentEnergy = MaxEnergy;

        Debug.Log(
            CharacterName +
            " Energy: " +
            currentEnergy
        );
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
            CharacterName +
            " Energy: " +
            currentEnergy
        );

        return true;
    }

    // CARD VALIDATION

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

    // DAMAGE SYSTEM

    public void TakeDamage(int damage)
    {
        if (damage <= 0 || IsDead())
            return;

        int originalDamage = damage;

        // Primeiro consome as defesas temporárias.

        for (int i = 0;
             i < temporaryDefenses.Count && damage > 0;
             i++)
        {
            TemporaryDefense defense =
                temporaryDefenses[i];

            int absorbed =
                Mathf.Min(defense.Amount, damage);

            defense.Amount -= absorbed;
            damage -= absorbed;
        }

        temporaryDefenses.RemoveAll(
            defense => defense.Amount <= 0
        );

        // Depois consome a defesa persistente.

        int persistentAbsorbed =
            Mathf.Min(persistentBlock, damage);

        persistentBlock -= persistentAbsorbed;
        damage -= persistentAbsorbed;

        // Por último, desconta a vida.

        int previousHealth = currentHealth;

        currentHealth = Mathf.Max(
            0,
            currentHealth - damage
        );

        Debug.Log(
            CharacterName +
            " | Incoming damage: " + originalDamage +
            " | Absorbed: " + (originalDamage - damage) +
            " | HP lost: " + (previousHealth - currentHealth)
        );

        Debug.Log(
            CharacterName +
            " | HP: " + currentHealth +
            " | Block: " + TemporaryBlock +
            " | Protection: " + persistentBlock
        );
    }

    // HEALING SYSTEM

    public void Heal(int amount)
    {
        if (amount <= 0 || IsDead())
            return;

        currentHealth = Mathf.Min(
            MaxHealth,
            currentHealth + amount
        );

        Debug.Log(
            CharacterName +
            " HP: " +
            currentHealth
        );
    }

    // DEFENSE SYSTEM

    public void AddBlock(
        int amount,
        Character source,
        DefenseType defenseType)
    {
        if (amount <= 0 || IsDead() || source == null)
            return;

        if (defenseType == DefenseType.Persistent)
        {
            persistentBlock += amount;
        }
        else
        {
            temporaryDefenses.Add(
                new TemporaryDefense
                {
                    Source = source,
                    Amount = amount
                }
            );
        }

        Debug.Log(
            CharacterName +
            " | Temporary Block: " + TemporaryBlock +
            " | Persistent Block: " + persistentBlock
        );
    }

    public void AddBlock(int amount)
    {
        AddBlock(
            amount,
            this,
            DefenseType.Temporary
        );
    }

    public void ExpireTemporaryBlock(Character source)
    {
        temporaryDefenses.RemoveAll(
            defense =>
                defense.Source == source ||
                defense.Source == null ||
                defense.Source.IsDead()
        );
    }

    public void ClearBlock()
    {
        temporaryDefenses.Clear();
        persistentBlock = 0;
    }

    // DEATH

    public bool IsDead()
    {
        return currentHealth <= 0;
    }
}