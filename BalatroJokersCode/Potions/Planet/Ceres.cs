using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace BalatroJokers.BalatroJokersCode.Potions.Planet;

public class Ceres() : BalatroJokersPlanetPotion
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(3), new DynamicVar("Cards2", 2M)];

    protected override IEnumerable<CardModel>? GetCardsForUpgrade(Player? player)
    {
        if (player == null) return null;

        int firstCount = DynamicVars.Cards.IntValue;
        int secondCount = DynamicVars["Cards2"].IntValue;
        var eligibleRarities = PileType.Deck.GetPile(player).Cards
            .Where(card => card.MaxUpgradeLevel > 0)
            .GroupBy(card => card.Rarity)
            .Select(rarity => rarity.GroupBy(card => card.Type).Select(type => type.ToList()).ToList())
            .Where(groups => groups.Any(first => first.Count >= firstCount &&
                groups.Any(second => second != first && second.Count >= secondCount)))
            .ToList();

        if (eligibleRarities.Count == 0) return null;

        var rng = player.RunState.Rng.Niche;
        var groups = rng.NextItem(eligibleRarities);
        var firstGroup = rng.NextItem(groups.Where(group => group.Count >= firstCount &&
            groups.Any(other => other != group && other.Count >= secondCount)).ToList());
        var secondGroup = rng.NextItem(groups.Where(group => group != firstGroup && group.Count >= secondCount).ToList());

        var shuffleRng = player.PlayerRng.NonCombatGeneration;
        return [.. firstGroup.StableShuffle(shuffleRng).Take(firstCount),
                .. secondGroup.StableShuffle(shuffleRng).Take(secondCount)];
    }
}