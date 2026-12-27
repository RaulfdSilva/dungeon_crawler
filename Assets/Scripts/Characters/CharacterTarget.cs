using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Character))]
[RequireComponent(typeof(BoxCollider2D))]
public class CharacterTarget : MonoBehaviour,
    IPointerClickHandler,
    IPointerEnterHandler,
    IPointerExitHandler
{
    [Header("References")]
    [SerializeField] private CombatManager combatManager;
    [SerializeField] private SpriteRenderer spriteRenderer;

    [Header("Target Colors")]
    [SerializeField] private Color attackColor =
        new Color32(255, 100, 100, 255);

    [SerializeField] private Color healColor =
        new Color32(100, 255, 150, 255);

    [SerializeField] private Color blockColor =
        new Color32(100, 180, 255, 255);

    [Header("Visual Settings")]
    [Range(0f, 1f)]
    [SerializeField] private float invalidBrightness = 0.35f;

    private Character character;
    private Color originalColor;
    private bool isHovered;
    private bool showingSelection;

    private void Awake()
    {
        character = GetComponent<Character>();

        if (spriteRenderer == null)
        {
            spriteRenderer =
                GetComponentInChildren<SpriteRenderer>();
        }

        if (spriteRenderer == null ||
            combatManager == null)
        {
            Debug.LogError(
                "CharacterTarget: missing references on " +
                gameObject.name,
                this
            );

            enabled = false;
            return;
        }

        originalColor = spriteRenderer.color;
    }

    private void Update()
    {
        if (!combatManager.IsSelectingTarget)
        {
            RestoreColor();
            return;
        }

        RefreshTargetVisual();
    }

    private void RefreshTargetVisual()
    {
        CardData card = combatManager.SelectedCard;

        bool isValid = combatManager.IsValidTarget(
            card,
            character
        );

        if (!showingSelection)
        {
            originalColor = spriteRenderer.color;
            showingSelection = true;
        }

        if (!isValid)
        {
            Color dimmed = originalColor;

            dimmed.r *= invalidBrightness;
            dimmed.g *= invalidBrightness;
            dimmed.b *= invalidBrightness;

            spriteRenderer.color = dimmed;
            return;
        }

        Color targetColor = GetTargetColor(card);

        float intensity = isHovered ? 0.9f : 0.45f;

        spriteRenderer.color = Color.Lerp(
            originalColor,
            targetColor,
            intensity
        );
    }

    private Color GetTargetColor(CardData card)
    {
        switch (card.Effect)
        {
            case CardEffect.DealDamage:
                return attackColor;

            case CardEffect.Heal:
                return healColor;

            case CardEffect.Block:
                return blockColor;

            default:
                return originalColor;
        }
    }

    private void RestoreColor()
    {
        if (!showingSelection || spriteRenderer == null)
            return;

        spriteRenderer.color = originalColor;
        showingSelection = false;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button !=
            PointerEventData.InputButton.Left)
        {
            return;
        }

        if (combatManager == null ||
            !combatManager.IsSelectingTarget)
        {
            return;
        }

        combatManager.SelectTarget(character);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovered = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovered = false;
    }

    private void OnDisable()
    {
        isHovered = false;
        RestoreColor();
    }
}