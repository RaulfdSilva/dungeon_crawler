using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CharacterUI : MonoBehaviour
{
    private Character character;

    [SerializeField] private Slider healthBar;
    [SerializeField] private TMP_Text healthText;

    private void Awake()
    {
        character = GetComponentInParent<Character>();
    }

    private void Update()
    {
        healthBar.maxValue = character.MaxHealth;
        healthBar.value = character.CurrentHealth;

        healthText.text = character.CurrentHealth
            + "/" + character.MaxHealth;
    }
}
