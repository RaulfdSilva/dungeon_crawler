using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CharacterUI : MonoBehaviour
{
    private Character character;

    [Header("Health")]
    [SerializeField] private Slider healthBar;
    [SerializeField] private TMP_Text healthText;

    [Header("Temporary Defense")]
    [SerializeField] private GameObject blockIndicator;
    [SerializeField] private TMP_Text blockText;

    [Header("Divine Protection")]
    [SerializeField] private GameObject protectionIndicator;
    [SerializeField] private TMP_Text protectionText;

    [Header("Combat Indicators")]
    [SerializeField] private TMP_Text activeIndicator;
    [SerializeField] private TMP_Text characterNameText;

    private void Awake()
    {
        character = GetComponentInParent<Character>();

        SetTurnActive(false);
    }

    private void Start()
    {
        characterNameText.text = character.CharacterName;

        RefreshUI();
    }

    private void Update()
    {
        RefreshUI();
    }

    private void RefreshUI()
    {
        RefreshHealth();
        RefreshBlock();
        RefreshProtection();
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
        int block = character.TemporaryBlock;

        blockIndicator.SetActive(block > 0);

        if (block > 0)
            blockText.text = block.ToString();
    }

    private void RefreshProtection()
    {
        int protection = character.PersistentBlock;

        protectionIndicator.SetActive(protection > 0);

        if (protection > 0)
            protectionText.text = protection.ToString();
    }

    public void SetTurnActive(bool isActive)
    {
        activeIndicator.gameObject.SetActive(isActive);
    }
}