using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class TurnManager : MonoBehaviour
{
    private List<TurnEntry> turnOrder =
        new List<TurnEntry>();

    private int currentTurnIndex = -1;
    private int currentRound;

    public int CurrentRound => currentRound;

    public IReadOnlyList<TurnEntry> TurnOrder =>
        turnOrder;

    public Character CurrentCharacter
    {
        get
        {
            if (currentTurnIndex < 0 ||
                currentTurnIndex >= turnOrder.Count)
            {
                return null;
            }

            return turnOrder[currentTurnIndex].Character;
        }
    }

    public void Initialize(
        Character[] playerParty,
        Character[] enemyParty)
    {
        turnOrder.Clear();

        AddCharacters(playerParty);
        AddCharacters(enemyParty);

        turnOrder = turnOrder
            .OrderByDescending(entry => entry.Initiative)
            .ThenByDescending(entry =>
                entry.Character.InitiativeModifier)
            .ToList();

        currentTurnIndex = -1;
        currentRound = 0;

        LogTurnOrder();
    }

    private void AddCharacters(Character[] characters)
    {
        foreach (Character character in characters)
        {
            if (character == null || character.IsDead())
                continue;

            int diceRoll = Random.Range(1, 21);

            TurnEntry entry = new TurnEntry(
                character, diceRoll
            );

            turnOrder.Add(entry);
        }
    }

    public bool AdvanceTurn()
    {
        if (turnOrder.Count == 0)
            return false;

        for (int i = 0; i < turnOrder.Count; i++)
        {
            currentTurnIndex++;

            if (currentTurnIndex >= turnOrder.Count)
                currentTurnIndex = 0;

            if (currentTurnIndex == 0)
            {
                currentRound++;

                Debug.Log(
                    "Round: " + currentRound
                );
            }

            Character character = CurrentCharacter;

            if (character == null || character.IsDead())
                continue;

            Debug.Log(
                "Current Turn: " +
                character.CharacterName
            );

            return true;
        }

        currentTurnIndex = -1;

        return false;
    }

    private void LogTurnOrder()
    {
        Debug.Log("=== INITIATIVE ORDER ===");

        for (int i = 0; i < turnOrder.Count; i++)
        {
            TurnEntry entry = turnOrder[i];

            Debug.Log(
                (i + 1) + ". " +
                entry.Character.CharacterName +
                " | D20: " + entry.DiceRoll +
                " | Modifier: " +
                entry.Character.InitiativeModifier +
                " | Initiative: " + entry.Initiative
            );
        }
    }
}
