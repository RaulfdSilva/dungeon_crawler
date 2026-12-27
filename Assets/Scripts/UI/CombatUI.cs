using System.Text;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CombatUI : MonoBehaviour
{
    [Header("Managers")]
    [SerializeField] private CombatManager combatManager;
    [SerializeField] private TurnManager turnManager;

    [Header("Combat Information")]
    [SerializeField] private TMP_Text energyText;
    [SerializeField] private TMP_Text roundText;
    [SerializeField] private TMP_Text initiativeText;
    [SerializeField] private TMP_Text turnText;

    [Header("Controls")]
    [SerializeField] private Button endTurnButton;

    private CharacterUI highlightedCharacter;

    private void OnEnable()
    {
        combatManager.OnCombatStateChanged += RefreshTurnUI;

        RefreshTurnUI();
    }

    private void OnDisable()
    {
        combatManager.OnCombatStateChanged -= RefreshTurnUI;

        ClearHighlight();
    }

    private void Update()
    {
        RefreshEnergy();
    }

    private void RefreshTurnUI()
    {
        CombatState state = combatManager.CurrentState;

        Character active = combatManager.ActiveCharacter;

        bool turnInProgress =
            state == CombatState.PlayerTurn ||
            state == CombatState.EnemyTurn;

        roundText.text = "Round: " + turnManager.CurrentRound;

        endTurnButton.interactable =
            state == CombatState.PlayerTurn;

        if (state == CombatState.Victory)
        {
            turnText.text = "VICTORY";
        }
        else if (state == CombatState.Defeat)
        {
            turnText.text = "DEFEAT";
        }
        else if (turnInProgress && active != null)
        {
            turnText.text = active.CharacterName + "'s Turn";
        }
        else
        {
            turnText.text = "Preparing combat...";
        }

        RefreshInitiative(turnInProgress ? active : null);
        RefreshHighlight(turnInProgress ? active : null);
        RefreshEnergy();
    }

    private void RefreshEnergy()
    {
        if (combatManager.CurrentState != CombatState.PlayerTurn)
        {
            energyText.text = "Energy: --";
            return;
        }

        energyText.text = "Energy: " +
            combatManager.CurrentEnergy + "/" +
            combatManager.MaxEnergy;
    }

    private void RefreshInitiative(Character active)
    {
        StringBuilder order = new StringBuilder();

        foreach (TurnEntry entry in turnManager.TurnOrder)
        {
            Character character = entry.Character;

            if (character == null)
                continue;

            if (order.Length > 0)
                order.Append("   |   ");

            string color = "#FFFFFF";

            if (character.IsDead())
                color = "#777777";
            else if (character == active)
                color = "#FFD166";

            order.Append("<color=" + color + ">");
            order.Append(character.CharacterName);
            order.Append(" (");
            order.Append(entry.Initiative);
            order.Append(")");
            order.Append("</color>");
        }

        initiativeText.text = order.ToString();
    }

    private void RefreshHighlight(Character active)
    {
        ClearHighlight();

        if (active == null || active.IsDead())
            return;

        highlightedCharacter =
            active.GetComponentInChildren<CharacterUI>();

        if (highlightedCharacter != null)
            highlightedCharacter.SetTurnActive(true);
    }

    private void ClearHighlight()
    {
        if (highlightedCharacter != null)
            highlightedCharacter.SetTurnActive(false);

        highlightedCharacter = null;
    }
}