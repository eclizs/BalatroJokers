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
internal static class CreatedCardUpgradePatch
{
    internal static readonly IReadOnlyDictionary<Type, Type> Replacements = new Dictionary<Type, Type>
    {
        [typeof(Begone)] = typeof(MinionStrike),
        [typeof(Charge)] = typeof(MinionDiveBomb),
        [typeof(Compact)] = typeof(Fuel),
        [typeof(Florescence)] = typeof(TheShot),
        [typeof(Guards)] = typeof(MinionSacrifice),
        [typeof(PrimalForce)] = typeof(GiantRock),
        [typeof(HiddenDaggers)] = typeof(Shiv),
        [typeof(StormOfSteel)] = typeof(Shiv),
        [typeof(TheMoon)] = typeof(Shiv),
        [typeof(Dirge)] = typeof(Soul),
        [typeof(Reave)] = typeof(Soul)
    };

    private static readonly Type[] RandomCardCreators =
    [
        typeof(Jackpot), typeof(Largesse), typeof(ManifestAuthority), typeof(Quasar),
        typeof(Splash), typeof(Stoke), typeof(TheLovers)
    ];

    internal static readonly IReadOnlySet<Type> Creators = Replacements.Keys.Concat(RandomCardCreators).ToHashSet();

    private static IEnumerable<MethodBase> TargetMethods()
    {
        foreach (var creator in Creators)
        {
            var onPlay = AccessTools.DeclaredMethod(creator, "OnPlay");
            yield return AccessTools.AsyncMoveNext(onPlay);
        }
    }

    private static void UpgradeReplacement(CardModel? replacement, CardPreviewStyle style, CardModel creator)
    {
        if (replacement == null) return;

        int level = creator.CurrentUpgradeLevel;
        while (replacement.CurrentUpgradeLevel < level)
        {
            int before = replacement.CurrentUpgradeLevel;
            PlanetUpgradePatch.UpgradeWithPlanet(replacement, style);
            if (replacement.CurrentUpgradeLevel <= before) break;
        }
    }

    private static void UpgradeReplacements(IEnumerable<CardModel> cards, CardPreviewStyle style, CardModel creator)
    {
        foreach (var card in cards)
            UpgradeReplacement(card, style, creator);
    }

    private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, MethodBase original)
    {
        var upgrade = AccessTools.Method(typeof(CardCmd), nameof(CardCmd.Upgrade), [typeof(CardModel), typeof(CardPreviewStyle)]);
        var upgradeBatch = AccessTools.Method(typeof(CardCmd), nameof(CardCmd.Upgrade), [typeof(IEnumerable<CardModel>), typeof(CardPreviewStyle)]);
        var singleHelper = AccessTools.Method(typeof(CreatedCardUpgradePatch), nameof(UpgradeReplacement));
        var batchHelper = AccessTools.Method(typeof(CreatedCardUpgradePatch), nameof(UpgradeReplacements));
        var creator = original.DeclaringType!.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
            .Single(field => field.FieldType == original.DeclaringType.DeclaringType);
        bool found = false;
        foreach (var instruction in instructions)
        {
            bool batch = instruction.Calls(upgradeBatch);
            if (batch || instruction.Calls(upgrade))
            {
                found = true;
                yield return new CodeInstruction(OpCodes.Ldarg_0).MoveLabelsFrom(instruction);
                yield return new CodeInstruction(OpCodes.Ldfld, creator);
                instruction.operand = batch ? batchHelper : singleHelper;
            }
            yield return instruction;
        }
        if (!found) throw new InvalidOperationException($"Could not find the generated card upgrade in {creator.FieldType.Name}.");
    }
}

[HarmonyPatch]
internal static class CreatedCardHoverTipPatch
{
    private static IEnumerable<MethodBase> TargetMethods() =>
        CreatedCardUpgradePatch.Replacements.Keys.Select(type => AccessTools.DeclaredPropertyGetter(type, "ExtraHoverTips"));

    private static void Postfix(CardModel __instance, IEnumerable<IHoverTip> __result)
    {
        int level = __instance.CurrentUpgradeLevel;
        if (level <= 1) return;

        Type replacement = CreatedCardUpgradePatch.Replacements[__instance.GetType()];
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
