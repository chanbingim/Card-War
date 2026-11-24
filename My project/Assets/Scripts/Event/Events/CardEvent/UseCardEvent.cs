using TurnCardGame.Data;

public readonly struct UseCardEvent
{
    public readonly bool          IsAll;
    public readonly Character     Target;

    public readonly CardUI        CardController;
    public readonly CardData      UseCard;

    public UseCardEvent(Character target, CardUI cardController, CardData data)
    {
        IsAll = false;
        CardController = cardController;
        Target = target;
        UseCard = data;
    }

    public UseCardEvent(Character target, CardData data)
    {
        IsAll = false;
        CardController = null;
        Target = target;
        UseCard = data;
    }

    public UseCardEvent(CardUI cardController, CardData data)
    {
        IsAll = true;
        CardController = cardController;
        Target = null;
        UseCard = data;
    }

    public UseCardEvent(CardData data)
    {
        IsAll = true;
        CardController = null;
        Target = null;
        UseCard = data;
    }
}
