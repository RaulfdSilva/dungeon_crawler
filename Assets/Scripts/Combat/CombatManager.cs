using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CombatManager : MonoBehaviour
{
    [Header("Parties")]
    [SerializeField] private Character[] playerParty;
    [SerializeField] private Character[] enemyParty;

    [Header("Player Characters")]
    [SerializeField] private Character warrior;
    [SerializeField] private Character cleric;

    [Header("Turn System")]
    [SerializeField] private TurnManager turnManager;

    [Header("Combat Settings")]
    [Min(0)]
    [SerializeField] private int enemyDamage = 5;

    [Min(0f)]
    [SerializeField] private float enemyActionDelay = 1f;

    private CombatState currentState;

    public CombatState CurrentState => currentState;

    public Character ActiveCharacter =>
        turnManager.CurrentCharacter;

    public int CurrentEnergy =>
        ActiveCharacter != null
            ? ActiveCharacter.CurrentEnergy
            : 0;

    public int MaxEnergy =>
        ActiveCharacter != null
            ? ActiveCharacter.MaxEnergy
            : 0;

    public int CurrentRound =>
        turnManager.CurrentRound;

    public int TurnNumber => CurrentRound;

    private void Start()
    {
        StartBattle();
    }

    // BATTLE INITIALIZATION

    private void StartBattle()
    {
        SetState(CombatState.Start);

        turnManager.Initialize(
            playerParty,
            enemyParty
        );

        if (!CheckBattleEnd())
            StartCoroutine(ProcessNextTurn());
    }

    // TURN SYSTEM

    private IEnumerator ProcessNextTurn()
    {
        while (!CheckBattleEnd())
        {
            if (!turnManager.AdvanceTurn())
                yield break;

            Character character = ActiveCharacter;

            character.StartTurn();

            if (character.IsEnemy)
            {
                SetState(CombatState.EnemyTurn);

                yield return new WaitForSeconds(
                    enemyActionDelay
                );

                ExecuteEnemyTurn(character);

                if (CheckBattleEnd())
                    yield break;
            }
            else
            {
                SetState(CombatState.PlayerTurn);

                Debug.Log(
                    "Player Turn: " +
                    character.CharacterName
                );

                yield break;
            }
        }
    }

    public void EndPlayerTurn()
    {
        if (currentState != CombatState.PlayerTurn)
            return;

        Debug.Log(
            "Turn ended: " +
            ActiveCharacter.CharacterName
        );

        SetState(CombatState.Start);

        StartCoroutine(ProcessNextTurn());
    }

    // ENEMY ACTIONS

   private void ExecuteEnemyTurn(Character enemy)
    {
        if (enemy == null || enemy.IsDead())
            return;

        Character target = GetRandomAlive(playerParty);

        if (target == null)
            return;

        target.TakeDamage(enemyDamage);

        Debug.Log(
            enemy.CharacterName +
            " attacked " +
            target.CharacterName
        );
    }

    private Character GetRandomAlive(Character[] party)
{
    List<Character> aliveCharacters =
        new List<Character>();

    foreach (Character character in party)
    {
        if (character != null && !character.IsDead())
        {
            aliveCharacters.Add(character);
        }
    }

    if (aliveCharacters.Count == 0)
        return null;

    int randomIndex = Random.Range(
        0, aliveCharacters.Count
    );

    return aliveCharacters[randomIndex];
}

    // CARD VALIDATION

    public bool CanPlayCard(CardData card)
    {
        if (card == null)
            return false;

        if (currentState != CombatState.PlayerTurn)
            return false;

        Character active = ActiveCharacter;

        if (active == null || active.IsDead())
            return false;

        Character owner = GetCardOwner(card.Owner);

        if (owner == null || owner != active)
            return false;

        if (!active.HasEnoughEnergy(card.EnergyCost))
            return false;

        return GetCardTarget(card) != null;
    }

    // CARD EXECUTION

    public void PlayCard(CardData card)
    {
        if (!CanPlayCard(card))
            return;

        Character active = ActiveCharacter;
        Character target = GetCardTarget(card);

        if (target == null)
            return;

        if (!active.SpendEnergy(card.EnergyCost))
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
        }

        Debug.Log(
            active.CharacterName +
            " played " +
            card.CardName
        );

        Debug.Log(
            "Target: " + target.CharacterName
        );

        CheckBattleEnd();
    }

    // CARD TARGETING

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
                        character.CurrentHealth <
                        character.MaxHealth)
                    {
                        return character;
                    }
                }

                return null;

            case CardEffect.Block:
                if (card.Owner == CardOwner.Warrior)
                    return ActiveCharacter;

                return GetFirstAlive(playerParty);

            default:
                return null;
        }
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

    // CHARACTER UTILITIES

    private Character GetFirstAlive(Character[] party)
    {
        foreach (Character character in party)
        {
            if (character != null && !character.IsDead())
                return character;
        }

        return null;
    }

    // BATTLE STATES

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

        Debug.Log(
            "Combat State: " + currentState
        );
    }
}
