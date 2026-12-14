using UnityEngine;

[CreateAssetMenu(
    fileName = "NewCharacter",
    menuName = "Characters/Character Data"
)]
public class CharacterData : ScriptableObject
{
    [Header("Identity")]
    [SerializeField] private string characterName;
    [SerializeField] private bool isEnemy;
    [SerializeField] private Sprite characterSprite;

    [Header("Combat Stats")]
    [Min(1)]
    [SerializeField] private int maxHealth = 20;

    [Min(0)]
    [SerializeField] private int maxEnergy = 3;

    [SerializeField] private int initiativeModifier = 0;

    [Header("Abilities")]
    [SerializeField] private CardData[] startingCards;

    public string CharacterName => characterName;
    public bool IsEnemy => isEnemy;
    public Sprite CharacterSprite => characterSprite;

    public int MaxHealth => maxHealth;
    public int MaxEnergy => maxEnergy;
    public int InitiativeModifier => initiativeModifier;

    public CardData[] StartingCards => startingCards;
}
