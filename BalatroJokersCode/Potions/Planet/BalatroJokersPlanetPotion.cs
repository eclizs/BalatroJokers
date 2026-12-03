using BalatroJokers.BalatroJokersCode.Patches;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Potions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace BalatroJokers.BalatroJokersCode.Potions;

public abstract class BalatroJokersPlanetPotion : BalatroJokersPotion
{
    public override PotionRarity Rarity => PotionRarity.Token;
    public override PotionUsage Usage => PotionUsage.AnyTime;
    public override TargetType TargetType => TargetType.AnyPlayer;

    protected abstract IEnumerable<CardModel>? GetCardsForUpgrade(Player? player);

    protected override Task OnUse(PlayerChoiceContext choiceContext, Creature? target)
    {
        var cardModels = GetCardsForUpgrade(target?.Player);
        if (cardModels == null) return Task.CompletedTask;
        foreach (CardModel card in cardModels)
            PlanetUpgradePatch.UpgradeWithPlanet(card);

        return Task.CompletedTask;
    }
}
