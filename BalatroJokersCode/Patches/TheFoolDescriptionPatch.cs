using BalatroJokers.BalatroJokersCode.Potions;
using BalatroJokers.BalatroJokersCode.Potions.Tarot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace BalatroJokers.BalatroJokersCode.Patches;

[HarmonyPatch(typeof(PotionModel), nameof(PotionModel.DynamicDescription), MethodType.Getter)]
internal static class TheFoolDescriptionPatch
{
    private static void Postfix(PotionModel __instance, LocString __result)
    {
        if (__instance is not TheFool fool) return;

        string name = fool.GetCopyTarget() switch
        {
            BalatroJokersTarotPotion tarot => $"[color=#C093F8]{tarot.Title.GetFormattedText()}[/color]",
            BalatroJokersPlanetPotion planet => $"[color=#96E3FC]{planet.Title.GetFormattedText()}[/color]",
            _ => string.Empty
        };
        __result.Add(new StringVar("LastTarotOrPlanetUsed", name));
    }
}
