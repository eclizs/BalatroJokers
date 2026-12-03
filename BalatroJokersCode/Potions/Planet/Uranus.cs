using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace BalatroJokers.BalatroJokersCode.Potions.Planet;

public class Uranus() : BalatroJokersPlanetPotion
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new RepeatVar(2), new CardsVar(2)];

    protected override IEnumerable<CardModel>? GetCardsForUpgrade(Player? player)
    {
        if (player == null) return null;

        var cards = PileType.Deck.GetPile(player).Cards
            .Where(card => card.MaxUpgradeLevel > 0)
            .ToList();

        if (cards.Count < 4) return null;

        var pairs = new List<(int First, int Second)>();
        for (int i = 0; i < cards.Count; i++)
        {
            for (int j = i + 1; j < cards.Count; j++)
            {
                if (cards[i].Rarity == cards[j].Rarity || cards[i].Type == cards[j].Type)
                    pairs.Add((i, j));
            }
        }

        var rng = player.PlayerRng.NonCombatGeneration;
        var shuffledPairs = pairs.StableShuffle(rng).ToList();

        foreach (var first in shuffledPairs)
        {
            var secondPairs = pairs.Where(pair =>
                pair.First != first.First && pair.First != first.Second &&
                pair.Second != first.First && pair.Second != first.Second).ToList();

            if (secondPairs.Count == 0) continue;

            var second = secondPairs[rng.NextInt(secondPairs.Count)];
            return
            [
                cards[first.First], cards[first.Second],
                cards[second.First], cards[second.Second]
            ];
        }

        return null;
    }
}