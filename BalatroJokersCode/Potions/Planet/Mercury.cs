using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace BalatroJokers.BalatroJokersCode.Potions.Planet;

public class Mercury() : BalatroJokersPlanetPotion
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(2)];

    protected override IEnumerable<CardModel>? GetCardsForUpgrade(Player? player)
    {
        if (player == null) return null;
        int count = DynamicVars.Cards.IntValue;
        var groups = PileType.Deck.GetPile(player).Cards
            .Where(card => card.MaxUpgradeLevel > 0)
            .GroupBy(card => card.Type)
            .Select(group => group.ToList())
            .Where(group => group.Count >= count)
            .ToList();

        if (groups.Count == 0) return null;

        var cards = player.RunState.Rng.Niche.NextItem(groups);
        return cards.StableShuffle(player.PlayerRng.NonCombatGeneration).Take(count).ToList();
    }
}