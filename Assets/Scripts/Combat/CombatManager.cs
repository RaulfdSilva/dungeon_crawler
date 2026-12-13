using UnityEngine;

public class CombatManager : MonoBehaviour
{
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

    public void StartBattle()
    {
        turnNumber = 0;

        SetState(CombatState.Start);
        StartPlayerTurn();
    }

    private void StartPlayerTurn()
    {
        turnNumber++;
        currentEnergy = maxEnergy;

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

        if (card.Effect != CardEffect.DealDamage)
            return false;

        return GetFirstAlive(enemyParty) != null;
    }

    public void PlayCard(CardData card)
    {
        if (!CanPlayCard(card))
            return;

        Character target = GetFirstAlive(enemyParty);

        currentEnergy -= card.EnergyCost;

        target.TakeDamage(card.EffectValue);

        Debug.Log("Played card: " + card.CardName);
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
