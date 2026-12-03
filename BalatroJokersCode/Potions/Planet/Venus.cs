using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace BalatroJokers.BalatroJokersCode.Potions.Planet;

public class Venus() : BalatroJokersPlanetPotion
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(3)];

    protected override IEnumerable<CardModel>? GetCardsForUpgrade(Player? player)
    {
        if (player == null) return null;
        int i = 0;
        List<CardModel> cardsForUpgrade;
        do
        {
            bool chooseRarity = Owner.PlayerRng.NonCombatGeneration.NextBool();

            List<CardRarity> cardRarities = [.. PileType.Deck.GetPile(player).Cards.Select(c => c.Rarity).Distinct()];
            List<CardType> cardTypes = [.. PileType.Deck.GetPile(player).Cards.Select(c => c.Type).Distinct()];

            IEnumerable<CardModel> cards;
            if (chooseRarity)
            {
                CardRarity rarity = player.RunState.Rng.Niche.NextItem(cardRarities);
                cards = PileType.Deck.GetPile(player).Cards.Where(c => c.Rarity == rarity && c.MaxUpgradeLevel > 0)
                    .ToList()
                    .StableShuffle(player.PlayerRng.NonCombatGeneration)
                    .Take(DynamicVars.Cards.IntValue);
            }
            else
            {
                CardType type = player.RunState.Rng.Niche.NextItem(cardTypes);
                cards = PileType.Deck.GetPile(player).Cards.Where(c => c.Type == type && c.MaxUpgradeLevel > 0).ToList()
                    .StableShuffle(player.PlayerRng.NonCombatGeneration)
                    .Take(DynamicVars.Cards.IntValue);
            }
            i++;
            cardsForUpgrade = [.. cards];
        } while (cardsForUpgrade.Count < DynamicVars.Cards.IntValue && i <= 50);

        return cardsForUpgrade.Count != DynamicVars.Cards.IntValue ? null : cardsForUpgrade;
    }
}