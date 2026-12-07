using BalatroJokers.BalatroJokersCode.Patches;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Random;

namespace BalatroJokers.BalatroJokersCode.Potions.Planet;

public class Neptune() : BalatroJokersPlanetPotion
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(1)];

    protected override IEnumerable<CardModel>? GetCardsForUpgrade(Player? player)
    {
        if (player == null) return null;
        
        Rng playerRng = player.PlayerRng.NonCombatGeneration;

        IEnumerable<CardModel> attack = PileType.Deck.GetPile(player).Cards
            .Where(c => c is { MaxUpgradeLevel: > 0, Type: CardType.Attack }).ToList()
            .StableShuffle(playerRng).Take(1);
        IEnumerable<CardModel> skill = PileType.Deck.GetPile(player).Cards
            .Where(c => c is { MaxUpgradeLevel: > 0, Type: CardType.Skill }).ToList()
            .StableShuffle(playerRng).Take(1);
        IEnumerable<CardModel> power = PileType.Deck.GetPile(player).Cards
            .Where(c => c is { MaxUpgradeLevel: > 0, Type: CardType.Power }).ToList()
            .StableShuffle(playerRng).Take(1);

        List<CardModel> cardsForUpgrade =
        [
            .. attack,
            .. skill,
            .. power
        ];
        
        return cardsForUpgrade.Count != 3 ? null : cardsForUpgrade;
    }
    
    protected override Task OnUse(PlayerChoiceContext choiceContext, Creature? target)
    {
        var cardModels = GetCardsForUpgrade(target?.Player);
        if (cardModels == null) return Task.CompletedTask;
        foreach (CardModel card in cardModels)
        {
            PlanetUpgradePatch.UpgradeWithPlanet(card);
        }
        foreach (CardModel card in cardModels)
        {
            PlanetUpgradePatch.UpgradeWithPlanet(card);
        }

        return Task.CompletedTask;
    }
}