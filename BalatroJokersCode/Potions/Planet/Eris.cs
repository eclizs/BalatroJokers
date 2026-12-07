using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace BalatroJokers.BalatroJokersCode.Potions.Planet;

public class Eris() : BalatroJokersPlanetPotion
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(5)];

    protected override IEnumerable<CardModel>? GetCardsForUpgrade(Player? player) =>
        GetRandomCardsOfSameRarity(player, DynamicVars.Cards.IntValue);
}