using System.Collections.Generic;
using UnityEngine;

public class HandUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CardUI cardPrefab;
    [SerializeField] private CombatManager combatManager;

    private List<CardUI> displayedCards =
        new List<CardUI>();

    private void OnEnable()
    {
        combatManager.OnCombatStateChanged += RefreshHand;

        RefreshHand();
    }

    private void OnDisable()
    {
        combatManager.OnCombatStateChanged -= RefreshHand;
    }

    public void RefreshHand()
    {
        ClearHand();

        if (combatManager.CurrentState != CombatState.PlayerTurn)
            return;

        Character activeCharacter =
            combatManager.ActiveCharacter;

        if (activeCharacter == null ||
            activeCharacter.IsDead() ||
            activeCharacter.IsEnemy)
        {
            return;
        }

        CardData[] cards =
            activeCharacter.Data.StartingCards;

        if (cards == null)
            return;

        foreach (CardData cardData in cards)
        {
            if (cardData != null)
                CreateCard(cardData);
        }
    }

    public void CreateCard(CardData cardData)
    {
        CardUI card = Instantiate(
            cardPrefab, transform
        );

        card.Initialize(
            cardData, combatManager
        );

        displayedCards.Add(card);
    }

    public void ClearHand()
    {
        foreach (CardUI card in displayedCards)
        {
            if (card != null)
            {
                card.gameObject.SetActive(false);
                Destroy(card.gameObject);
            }
        }

        displayedCards.Clear();
    }
}
