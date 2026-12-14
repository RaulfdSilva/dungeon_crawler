public class TurnEntry
{
    public Character Character { get; }
    public int DiceRoll { get; }
    public int Initiative { get; }

    public TurnEntry(Character character, int diceRoll)
    {
        Character = character;
        DiceRoll = diceRoll;

        Initiative = diceRoll +
                     character.InitiativeModifier;
    }
}