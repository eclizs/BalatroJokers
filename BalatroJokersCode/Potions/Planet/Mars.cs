using BalatroJokers.BalatroJokersCode.Patches;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace BalatroJokers.BalatroJokersCode.Potions.Planet;

public class Mars() : BalatroJokersPlanetPotion
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(4)];

    protected override IEnumerable<CardModel>? GetCardsForUpgrade(Player? player) =>
        GetRandomCardsOfSameType(player, DynamicVars.Cards.IntValue);
}