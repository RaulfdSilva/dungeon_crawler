using UnityEngine;
using UnityEngine.UI;
using TMPro;

[RequireComponent(typeof(Button))]
public class CardUI : MonoBehaviour
{
    private CardData cardData;
    private CombatManager combatManager;

    [Header("UI References")]
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text costText;
    [SerializeField] private TMP_Text descriptionText;
    [SerializeField] private TMP_Text ownerText;
    private Image artworkImage;

    private Button cardButton;

    private void Awake()
    {
        cardButton = GetComponent<Button>();
        cardButton.interactable = false;

         artworkImage = transform.Find("Artwork")
            .GetComponent<Image>();
    }

    public void Initialize(CardData data, CombatManager manager)
    {
        cardData = data;
        combatManager = manager;

        RefreshCard();
    }

    private void Update()
    {
        cardButton.interactable =
            combatManager != null &&
            cardData != null &&
            combatManager.CanPlayCard(cardData);
    }

    private void RefreshCard()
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
        if (combatManager != null && cardData != null)
        {
            combatManager.PlayCard(cardData);
        }
    }
}
