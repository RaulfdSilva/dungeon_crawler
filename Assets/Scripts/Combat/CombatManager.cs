using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class CombatManager : MonoBehaviour
{
    [Header("Parties")]
    [SerializeField] private Character[] playerParty;
    [SerializeField] private Character[] enemyParty;

    [Header("Turn System")]
    [SerializeField] private TurnManager turnManager;

    [Header("Combat Settings")]
    [Min(0)]
    [SerializeField] private int enemyDamage = 5;

    [Min(0f)]
    [SerializeField] private float enemyActionDelay = 1f;

    [Header("Target Selection")]
    [SerializeField] private CardData selectedCard;

    public CardData SelectedCard => selectedCard;

    public bool IsSelectingTarget => selectedCard != null;

    private CombatState currentState;

    public event System.Action OnCombatStateChanged;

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

    // DEFENSE DURATION
    private void ClearAllDefenses()
    {
        foreach (Character character in playerParty)
        {
            if (character != null)
                character.ClearBlock();
        }

        foreach (Character character in enemyParty)
        {
            if (character != null)
                character.ClearBlock();
        }
    }
    private void ExpireTemporaryDefenses(Character source)
    {
        foreach (Character character in playerParty)
        {
            if (character != null)
            {
                character.ExpireTemporaryBlock(source);
            }
        }

        foreach (Character character in enemyParty)
        {
            if (character != null)
            {
                character.ExpireTemporaryBlock(source);
            }
        }
    }

    private void Update()
    {
        if (!IsSelectingTarget)
            return;

        bool pressedEscape =
            Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame;

        bool pressedRightClick =
            Mouse.current != null &&
            Mouse.current.rightButton.wasPressedThisFrame;

        if (pressedEscape || pressedRightClick)
        {
            CancelCardSelection();
        }
    }

    public void CancelCardSelection()
    {
        selectedCard = null;
    }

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

            ExpireTemporaryDefenses(character);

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

    if (active == null ||
        active.IsDead() ||
        active.IsEnemy)
    {
        return false;
    }

    if (!active.HasCard(card))
        return false;

    if (!active.HasEnoughEnergy(card.EnergyCost))
        return false;

    return HasValidTarget(card);
}

// CARD SELECTION

public void PlayCard(CardData card)
{
    if (selectedCard == card)
    {
        CancelCardSelection();
        return;
    }

    if (!CanPlayCard(card))
        return;

    selectedCard = card;

    Debug.Log(
        "Selected card: " + selectedCard.CardName
    );
}

// TARGET VALIDATION

private bool HasValidTarget(CardData card)
{
    foreach (Character character in playerParty)
    {
        if (IsValidTarget(card, character))
            return true;
    }

    foreach (Character character in enemyParty)
    {
        if (IsValidTarget(card, character))
            return true;
    }

    return false;
}

public bool IsValidTarget(
    CardData card,
    Character target)
{
    if (card == null || target == null)
        return false;

    if (target.IsDead())
        return false;

    bool isAlly =
        System.Array.IndexOf(playerParty, target) >= 0;

    bool isEnemy =
        System.Array.IndexOf(enemyParty, target) >= 0;

    switch (card.Effect)
    {
        case CardEffect.DealDamage:

            return isEnemy;

        case CardEffect.Heal:

            return isAlly &&
                   target.CurrentHealth < target.MaxHealth;

        case CardEffect.Block:

            return isAlly;

        default:

            return false;
    }
}

// TARGET SELECTION

public void SelectTarget(Character target)
{
    if (selectedCard == null)
        return;

    if (!CanPlayCard(selectedCard))
    {
        CancelCardSelection();
        return;
    }

    if (!IsValidTarget(selectedCard, target))
        return;

    ExecuteSelectedCard(target);
}

// CARD EXECUTION

private void ExecuteSelectedCard(Character target)
{
        Character active = ActiveCharacter;
        CardData card = selectedCard;

        if (!active.SpendEnergy(card.EnergyCost))
            return;

        CancelCardSelection();

        switch (card.Effect)
        {
            case CardEffect.DealDamage:

                target.TakeDamage(card.EffectValue);
                break;

            case CardEffect.Heal:

                target.Heal(card.EffectValue);
                break;

           case CardEffect.Block:

                target.AddBlock(
                    card.EffectValue,
                    active,
                    card.Defense
                );

            break;
        }

        Debug.Log(
            active.CharacterName +
            " played " +
            card.CardName +
            " on " +
            target.CharacterName
        );

        CheckBattleEnd();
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
        CancelCardSelection();

        currentState = newState;

        if (currentState == CombatState.Victory ||
            currentState == CombatState.Defeat)
        {
            ClearAllDefenses();
        }

        Debug.Log(
            "Combat State: " + currentState
        );

        OnCombatStateChanged?.Invoke();
    }
}
