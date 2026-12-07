using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace BalatroJokers.BalatroJokersCode.Potions.Planet;

public class Earth() : BalatroJokersPlanetPotion
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(2), new DynamicVar("Cards2", 1M)];

    protected override IEnumerable<CardModel>? GetCardsForUpgrade(Player? player)
    {
        var firstGroup = GetRandomCardsOfSameType(player, DynamicVars.Cards.IntValue);
        if (firstGroup == null) return null;
        var firstList = firstGroup.ToList();
        List<CardModel> secondList;

        var i = 0;
        do
        {
            secondList =
                [.. GetRandomCardsOfSameType(player, DynamicVars["Cards2"].IntValue) ?? []];
            i++;
        } while (secondList[0].Type == firstList[0].Type && i <= 50);
        
        return (secondList[0].Type == firstList[0].Type) ? null : [.. firstList, .. secondList];

    }
}