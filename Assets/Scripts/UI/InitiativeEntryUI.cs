using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InitiativeEntryUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Image border;
    [SerializeField] private Image background;
    [SerializeField] private TMP_Text characterNameText;
    [SerializeField] private TMP_Text initiativeValueText;

    [Header("Colors")]
    [SerializeField] private Color normalBorder =
        new Color32(88, 106, 125, 255);

    [SerializeField] private Color activeBorder =
        new Color32(229, 189, 99, 255);

    [SerializeField] private Color normalBackground =
        new Color32(27, 38, 53, 255);

    [SerializeField] private Color normalText =
        new Color32(240, 242, 245, 255);

    [SerializeField] private Color deadText =
        new Color32(110, 120, 135, 255);

    private Character character;

    public void Setup(Character target, int initiative)
    {
        character = target;

        characterNameText.text = character.CharacterName;
        initiativeValueText.text = initiative.ToString();

        Refresh(null);
    }

    public void Refresh(Character activeCharacter)
    {
        if (character == null)
            return;

        bool isDead = character.IsDead();

        bool isActive =
            character == activeCharacter && !isDead;

        border.color = isActive
            ? activeBorder
            : normalBorder;

        background.color = normalBackground;

        characterNameText.color = isDead
            ? deadText
            : isActive
                ? activeBorder
                : normalText;

        initiativeValueText.color = isDead
            ? deadText
            : normalText;
    }
}