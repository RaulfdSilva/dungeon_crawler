using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CardUI : MonoBehaviour
{
    [SerializeField] private CardData cardData;
    [SerializeField] private CombatManager combatManager;

    [Header("UI References")]
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text costText;
    [SerializeField] private TMP_Text descriptionText;
    [SerializeField] private TMP_Text ownerText;
    [SerializeField] private Image artworkImage;

    private Button cardButton;

    private void Awake()
    {
        cardButton = GetComponent<Button>();
    }

    private void Start()
    {
        RefreshCard();
    }

    private void Update()
    {
        cardButton.interactable =
            combatManager != null &&
            combatManager.CanPlayCard(cardData);
    }

    public void SetCard(CardData data)
    {
        cardData = data;
        RefreshCard();
    }

    public void RefreshCard()
    {
        if (cardData == null)
            return;

        nameText.text = cardData.CardName;
        costText.text = cardData.EnergyCost.ToString();
        descriptionText.text = cardData.Description;
        ownerText.text = cardData.Owner.ToString();

        artworkImage.sprite = cardData.Artwork;
    }

    public void OnCardClicked()
    {
        if (combatManager != null)
        {
            combatManager.PlayCard(cardData);
        }
    }
}
