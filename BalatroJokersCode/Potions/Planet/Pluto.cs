using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace BalatroJokers.BalatroJokersCode.Potions;

public class Pluto() : BalatroJokersPlanetPotion
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(1)];

    protected override IEnumerable<CardModel>? GetCardsForUpgrade(Player? player)
    {
        return player == null
            ? null
            : PileType.Deck.GetPile(player).Cards.Where(c => c is { MaxUpgradeLevel: > 0 }).ToList()
                .StableShuffle(player.PlayerRng.NonCombatGeneration).Take(DynamicVars.Cards.IntValue);
    }
}