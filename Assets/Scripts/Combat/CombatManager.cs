using UnityEngine;

public class CombatManager : MonoBehaviour
{
    [SerializeField] private Character[] playerParty;
    [SerializeField] private Character[] enemyParty;

    private CombatState currentState;
    private int turnNumber;

    public CombatState CurrentState => currentState;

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

        SetState(CombatState.PlayerTurn);

        Debug.Log("Turn: " + turnNumber);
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
            if (enemy.IsDead())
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
            if (!character.IsDead())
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
