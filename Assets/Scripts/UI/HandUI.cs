using UnityEngine;

public class HandUI : MonoBehaviour
{
    [SerializeField] private CardUI cardPrefab;
    [SerializeField] private CombatManager combatManager;

    [SerializeField] private CardData[] testCards;

    private void Start()
    {
        foreach (CardData card in testCards)
        {
            CreateCard(card);
        }
    }

    public void CreateCard(CardData cardData)
    {
        CardUI card = Instantiate(cardPrefab, transform);

        card.Initialize(cardData, combatManager);
    }
}
