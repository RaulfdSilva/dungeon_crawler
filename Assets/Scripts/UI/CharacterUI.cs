using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CharacterUI : MonoBehaviour
{
    private Character character;

    [Header("Health")]
    [SerializeField] private Slider healthBar;
    [SerializeField] private TMP_Text healthText;

    [Header("Combat Indicators")]
    [SerializeField] private GameObject blockIndicator;
    [SerializeField] private TMP_Text blockText;
    [SerializeField] private TMP_Text activeIndicator;
    [SerializeField] private TMP_Text characterNameText;

    private void Awake()
    {
        character = GetComponentInParent<Character>();

        characterNameText.text = character.CharacterName;

        SetTurnActive(false);
    }

    private void Update()
    {
        RefreshHealth();
        RefreshBlock();
    }

    private void RefreshHealth()
    {
        healthBar.maxValue = character.MaxHealth;
        healthBar.value = character.CurrentHealth;

        healthText.text =
            character.CurrentHealth + "/" +
            character.MaxHealth;
    }

    private void RefreshBlock()
    {
        blockIndicator.SetActive(character.CurrentBlock > 0);

        blockText.text = character.CurrentBlock.ToString();
    }

    public void SetTurnActive(bool isActive)
    {
        activeIndicator.gameObject.SetActive(isActive);
    }
}