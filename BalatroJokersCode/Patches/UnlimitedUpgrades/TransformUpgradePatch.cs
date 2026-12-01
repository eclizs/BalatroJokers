using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Nodes.CommonUi;

namespace BalatroJokers.BalatroJokersCode.Patches;

[HarmonyPatch]
internal static class TransformUpgradePatch
{
    internal static readonly IReadOnlyDictionary<Type, Type> Replacements = new Dictionary<Type, Type>
    {
        [typeof(Begone)] = typeof(MinionStrike),
        [typeof(Charge)] = typeof(MinionDiveBomb),
        [typeof(Compact)] = typeof(Fuel),
        [typeof(Florescence)] = typeof(TheShot),
        [typeof(Guards)] = typeof(MinionSacrifice),
        [typeof(PrimalForce)] = typeof(GiantRock)
    };

    private static IEnumerable<MethodBase> TargetMethods()
    {
        foreach (var creator in Replacements.Keys)
        {
            var onPlay = AccessTools.DeclaredMethod(creator, "OnPlay");
            yield return AccessTools.AsyncMoveNext(onPlay);
        }
    }

    private static void UpgradeReplacement(CardModel replacement, CardPreviewStyle style, CardModel creator)
    {
        int level = creator.CurrentUpgradeLevel;
        for (int i = replacement.CurrentUpgradeLevel; i < level; i++)
            PlanetUpgradePatch.UpgradeWithPlanet(replacement, style);
    }

    private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, MethodBase original)
    {
        var upgrade = AccessTools.Method(typeof(CardCmd), nameof(CardCmd.Upgrade), [typeof(CardModel), typeof(CardPreviewStyle)]);
        var codes = instructions.ToList();
        var call = codes.Single(instruction => instruction.Calls(upgrade));
        var creator = original.DeclaringType!.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
            .Single(field => field.FieldType == original.DeclaringType.DeclaringType);
        int index = codes.IndexOf(call);
        codes.Insert(index, new CodeInstruction(OpCodes.Ldarg_0).MoveLabelsFrom(call));
        codes.Insert(index + 1, new CodeInstruction(OpCodes.Ldfld, creator));
        call.operand = AccessTools.Method(typeof(TransformUpgradePatch), nameof(UpgradeReplacement));
        return codes;
    }
}

[HarmonyPatch]
internal static class TransformHoverTipPatch
{
    private static IEnumerable<MethodBase> TargetMethods() =>
        TransformUpgradePatch.Replacements.Keys.Select(type => AccessTools.DeclaredPropertyGetter(type, "ExtraHoverTips"));

    private static void Postfix(CardModel __instance, IEnumerable<IHoverTip> __result)
    {
        int level = __instance.CurrentUpgradeLevel;
        if (level <= 1) return;

        Type replacement = TransformUpgradePatch.Replacements[__instance.GetType()];
        foreach (var tip in __result.OfType<CardHoverTip>())
        {
            if (tip.Card.GetType() != replacement) continue;
            for (int i = tip.Card.CurrentUpgradeLevel; i < level; i++)
            {
                PlanetUpgradeReplayPatch.ReplayUpgrade(tip.Card, true);
                tip.Card.FinalizeUpgradeInternal();
            }
        }
    }
}
