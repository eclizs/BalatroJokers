using BalatroJokers.BalatroJokersCode.Patches;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Potions;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace BalatroJokers.BalatroJokersCode.Potions;

public abstract class BalatroJokersPlanetPotion : BalatroJokersPotion
{
    public override PotionRarity Rarity => PotionRarity.Token;
    public override PotionUsage Usage => PotionUsage.AnyTime;
    public override TargetType TargetType => TargetType.AnyPlayer;

    protected abstract IEnumerable<CardModel>? GetCardsForUpgrade(Player? player);

    protected static IEnumerable<CardModel>? GetRandomCardsOfSameType(Player? player, int count)
    {
        if (player == null) return null;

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
    protected static IEnumerable<CardModel>? GetRandomCardsOfSameRarity(Player? player, int count)
    {
        if (player == null) return null;

        var groups = PileType.Deck.GetPile(player).Cards
            .Where(card => card.MaxUpgradeLevel > 0)
            .GroupBy(card => card.Rarity)
            .Select(group => group.ToList())
            .Where(group => group.Count >= count)
            .ToList();

        if (groups.Count == 0) return null;

        var cards = player.RunState.Rng.Niche.NextItem(groups);
        return cards.StableShuffle(player.PlayerRng.NonCombatGeneration).Take(count).ToList();
    }

    protected override Task OnUse(PlayerChoiceContext choiceContext, Creature? target)
    {
        var cardModels = GetCardsForUpgrade(target?.Player);
        if (cardModels == null) return Task.CompletedTask;
        foreach (CardModel card in cardModels)
            PlanetUpgradePatch.UpgradeWithPlanet(card);

        return Task.CompletedTask;
    }
}
