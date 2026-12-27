using System.Collections.Generic;
using UnityEngine;

public class InitiativeUI : MonoBehaviour
{
    [Header("Managers")]
    [SerializeField] private CombatManager combatManager;
    [SerializeField] private TurnManager turnManager;

    [Header("Interface")]
    [SerializeField] private Transform container;
    [SerializeField] private InitiativeEntryUI entryPrefab;

    private readonly List<InitiativeEntryUI> entries =
        new List<InitiativeEntryUI>();

    private void OnEnable()
    {
        combatManager.OnCombatStateChanged += RefreshUI;
        RefreshUI();
    }

    private void OnDisable()
    {
        combatManager.OnCombatStateChanged -= RefreshUI;
    }

    private void BuildInitiative()
    {
        ClearEntries();

        foreach (TurnEntry entry in turnManager.TurnOrder)
        {
            InitiativeEntryUI newEntry = Instantiate(
                entryPrefab,
                container
            );

            newEntry.Setup(
                entry.Character,
                entry.Initiative
            );

            entries.Add(newEntry);
        }
    }

    private void RefreshUI()
    {
        if (combatManager.CurrentState == CombatState.Start)
        {
            ClearEntries();
            return;
        }

        if (entries.Count != turnManager.TurnOrder.Count)
        {
            BuildInitiative();
        }

        bool isCombatTurn =
            combatManager.CurrentState == CombatState.PlayerTurn ||
            combatManager.CurrentState == CombatState.EnemyTurn;

        Character activeCharacter = isCombatTurn
            ? turnManager.CurrentCharacter
            : null;

        foreach (InitiativeEntryUI entry in entries)
        {
            entry.Refresh(activeCharacter);
        }
    }

    private void ClearEntries()
    {
        foreach (InitiativeEntryUI entry in entries)
        {
            entry.gameObject.SetActive(false);
            Destroy(entry.gameObject);
        }

        entries.Clear();
    }
}