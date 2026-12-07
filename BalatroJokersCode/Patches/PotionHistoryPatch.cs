using BalatroJokers.BalatroJokersCode.Pools;
using BalatroJokers.BalatroJokersCode.Potions;
using BalatroJokers.BalatroJokersCode.Potions.Tarot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Models;

namespace BalatroJokers.BalatroJokersCode.Patches;

[HarmonyPatch(typeof(Hook), nameof(Hook.AfterPotionUsed))]
internal static class PotionHistoryPatch
{
    private static void Prefix(PotionModel potion)
    {
        if (potion is not BalatroJokersPotion || potion is TheFool) return;

        var id = potion.CanonicalInstance.Id;
        if (potion is BalatroJokersPlanetPotion) PlanetHistory.RecordUse(potion.Owner, id);
        
        bool valid =
            ModelDb.PotionPool<BalatroJokersTarotPotionPool>()
                .AllPotions.Contains(potion.CanonicalInstance)
            || ModelDb.PotionPool<BalatroJokersPlanetPotionPool>()
                .AllPotions.Contains(potion.CanonicalInstance);

        if (valid)
            TarotHistory.LastUsed[potion.Owner] = potion.CanonicalInstance.Id;
    }
}
