using UnityEngine;

public class CombatManager : MonoBehaviour
{
    [Header("Turn System")]
    [SerializeField] private TurnManager turnManager;
    [SerializeField] private Character[] playerParty;
    [SerializeField] private Character[] enemyParty;

    [Header("Heroes")]
    [SerializeField] private Character warrior;
    [SerializeField] private Character cleric;

    [Header("Energy")]
    [SerializeField] private int maxEnergy = 3;

    private int currentEnergy;
    private int turnNumber;
    private CombatState currentState;

    public CombatState CurrentState => currentState;
    public int CurrentEnergy => currentEnergy;
    public int MaxEnergy => maxEnergy;
    public int TurnNumber => turnNumber;

    private void Start()
    {
        StartBattle();
    }

    private void StartBattle()
    {
        turnNumber = 0;

        SetState(CombatState.Start);

        turnManager.Initialize(playerParty, enemyParty);

        turnManager.AdvanceTurn();

        StartPlayerTurn();
    }

    private void StartPlayerTurn()
    {
        turnNumber++;
        currentEnergy = maxEnergy;

        foreach (Character character in playerParty)
        {
            if (character != null)
                character.ClearBlock();
        }

        SetState(CombatState.PlayerTurn);

        Debug.Log("Turn: " + turnNumber);
        Debug.Log("Energy: " + currentEnergy);
    }

    public bool CanPlayCard(CardData card)
    {
        if (card == null)
            return false;

        if (currentState != CombatState.PlayerTurn)
            return false;

        if (currentEnergy < card.EnergyCost)
            return false;

        Character owner = GetCardOwner(card.Owner);

        if (owner == null || owner.IsDead())
            return false;

        return GetCardTarget(card) != null;
    }

    private Character GetCardTarget(CardData card)
    {
        switch (card.Effect)
        {
            case CardEffect.DealDamage:
                return GetFirstAlive(enemyParty);

            case CardEffect.Heal:
                foreach (Character character in playerParty)
                {
                    if (character != null &&
                        !character.IsDead() &&
                        character.CurrentHealth < character.MaxHealth)
                    {
                        return character;
                    }
                }

                return null;

            case CardEffect.Block:
                if (card.Owner == CardOwner.Warrior)
                    return GetCardOwner(card.Owner);

                return GetFirstAlive(playerParty);

            default:
                return null;
        }
    }

    public void PlayCard(CardData card)
    {
        if (!CanPlayCard(card))
        return;

        Character target = GetCardTarget(card);

        if (target == null)
            return;

        switch (card.Effect)
        {
            case CardEffect.DealDamage:
                target.TakeDamage(card.EffectValue);
                break;

            case CardEffect.Heal:
                target.Heal(card.EffectValue);
                break;

            case CardEffect.Block:
                target.AddBlock(card.EffectValue);
                break;

            default:
                return;
        }

        currentEnergy -= card.EnergyCost;

        Debug.Log("Played card: " + card.CardName);
        Debug.Log("Target: " + target.CharacterName);
        Debug.Log("Energy: " + currentEnergy);

        CheckBattleEnd();
    }

    private Character GetCardOwner(CardOwner owner)
    {
        switch (owner)
        {
            case CardOwner.Warrior:
                return warrior;

            case CardOwner.Cleric:
                return cleric;

            default:
                return null;
        }
    }

    public void EndPlayerTurn()
    {
        if (currentState != CombatState.PlayerTurn)
            return;

        StartEnemyTurn();
    }

    private void StartEnemyTurn()
    {
        SetState(CombatState.EnemyTurn);

        foreach (Character enemy in enemyParty)
        {
            if (enemy == null || enemy.IsDead())
                continue;

            Character target = GetFirstAlive(playerParty);

            if (target == null)
                break;

            target.TakeDamage(5);

            Debug.Log(enemy.CharacterName +
                " attacked " + target.CharacterName);
        }

        if (!CheckBattleEnd())
        {
            StartPlayerTurn();
        }
    }

    private Character GetFirstAlive(Character[] party)
    {
        foreach (Character character in party)
        {
            if (character != null && !character.IsDead())
                return character;
        }

        return null;
    }

    private bool CheckBattleEnd()
    {
        if (GetFirstAlive(playerParty) == null)
        {
            SetState(CombatState.Defeat);
            return true;
        }

        if (GetFirstAlive(enemyParty) == null)
        {
            SetState(CombatState.Victory);
            return true;
        }

        return false;
    }

    private void SetState(CombatState newState)
    {
        currentState = newState;

        Debug.Log("Combat State: " + currentState);
    }
}
