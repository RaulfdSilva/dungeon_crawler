using UnityEngine;

[CreateAssetMenu(
    fileName = "NewCard",
    menuName = "Cards/Card Data")]
public class CardData : ScriptableObject
{
    [SerializeField] private string cardName;

    [TextArea]
    [SerializeField] private string description;

    [SerializeField] private Sprite artwork;

    [SerializeField] private CardOwner owner;

    [SerializeField] private CardEffect effect;

    [Min(0)]
    [SerializeField] private int energyCost = 1;

    [Min(0)]
    [SerializeField] private int effectValue = 6;

    public string CardName => cardName;
    public string Description => description;
    public Sprite Artwork => artwork;
    public CardOwner Owner => owner;
    public CardEffect Effect => effect;
    public int EnergyCost => energyCost;
    public int EffectValue => effectValue;
}
