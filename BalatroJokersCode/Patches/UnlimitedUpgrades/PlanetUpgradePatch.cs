using System.Reflection;
using System.Reflection.Emit;
using BalatroJokers.BalatroJokersCode.Patches.UnlimitedUpgrades;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Nodes.CommonUi;

namespace BalatroJokers.BalatroJokersCode.Patches;

[HarmonyPatch]
internal static class PlanetUpgradePatch
{
    [ThreadStatic]
    private static CardModel? _planetUpgradeTarget;

    internal static void UpgradeWithPlanet(CardModel card, CardPreviewStyle style = CardPreviewStyle.GridLayout)
    {
        CardModel? previous = _planetUpgradeTarget;
        _planetUpgradeTarget = card;
        try
        {
            CardCmd.Upgrade(card, style);
        }
        finally
        {
            _planetUpgradeTarget = previous;
        }
    }

    internal static void UpgradeToLevel(CardModel card, int level, CardPreviewStyle style = CardPreviewStyle.GridLayout)
    {
        while (card.CurrentUpgradeLevel < level)
        {
            int previousLevel = card.CurrentUpgradeLevel;
            UpgradeWithPlanet(card, style);
            if (card.CurrentUpgradeLevel <= previousLevel) break;
        }
    }

    private static int GetEligibilityLimit(CardModel card)
    {
        int normalLimit = card.MaxUpgradeLevel;
        return normalLimit > 0 && ReferenceEquals(card, _planetUpgradeTarget)
            ? int.MaxValue
            : normalLimit;
    }

    private static int GetAssignmentLimit(CardModel card)
    {
        return ReferenceEquals(card, PlanetUpgradeReplayPatch.RestoringCard)
            ? int.MaxValue
            : GetEligibilityLimit(card);
    }

    private static IEnumerable<MethodBase> TargetMethods()
    {
        yield return AccessTools.PropertyGetter(typeof(CardModel), nameof(CardModel.IsUpgradable));
        yield return AccessTools.PropertySetter(typeof(CardModel), nameof(CardModel.CurrentUpgradeLevel));
    }

    private static IEnumerable<CodeInstruction> Transpiler(
        IEnumerable<CodeInstruction> instructions, MethodBase original)
    {
        var getter = AccessTools.PropertyGetter(typeof(CardModel), nameof(CardModel.MaxUpgradeLevel));
        var helper = AccessTools.Method(typeof(PlanetUpgradePatch),
            original.Name == "get_IsUpgradable" ? nameof(GetEligibilityLimit) : nameof(GetAssignmentLimit));
        return ReplaceCall(instructions, getter, helper, original);
    }

    internal static IEnumerable<CodeInstruction> ReplaceCall(
        IEnumerable<CodeInstruction> instructions, MethodInfo calledMethod, MethodInfo replacement, MethodBase original)
    {
        var codes = instructions.ToList();
        var call = codes.SingleOrDefault(instruction => instruction.Calls(calledMethod))
            ?? throw new InvalidOperationException($"Could not find {calledMethod.Name} in {original.Name}.");

        call.opcode = OpCodes.Call;
        call.operand = replacement;
        return codes;
    }
}

[HarmonyPatch(typeof(CardModel), nameof(CardModel.Title), MethodType.Getter)]
internal static class PlanetUpgradeTitlePatch
{
    private static int GetTitleUpgradeLimit(CardModel card)
    {
        return Math.Max(card.MaxUpgradeLevel, card.CurrentUpgradeLevel);
    }

    private static IEnumerable<CodeInstruction> Transpiler(
        IEnumerable<CodeInstruction> instructions, MethodBase original)
    {
        var getter = AccessTools.PropertyGetter(typeof(CardModel), nameof(CardModel.MaxUpgradeLevel));
        var helper = AccessTools.Method(typeof(PlanetUpgradeTitlePatch), nameof(GetTitleUpgradeLimit));
        return PlanetUpgradePatch.ReplaceCall(instructions, getter, helper, original);
    }
}

[HarmonyPatch]
internal static class PlanetUpgradeReplayPatch
{
    internal static readonly MethodInfo UpgradeMethod =
        AccessTools.Method(typeof(CardModel), nameof(CardModel.UpgradeInternal), [typeof(bool)])
        ?? AccessTools.Method(typeof(CardModel), nameof(CardModel.UpgradeInternal), Type.EmptyTypes)
        ?? throw new MissingMethodException(typeof(CardModel).FullName, nameof(CardModel.UpgradeInternal));

    private static readonly Action<CardModel, bool> InvokeUpgrade = CreateUpgradeInvoker();

    [ThreadStatic]
    private static CardModel? _restoringCard;

    internal static CardModel? RestoringCard => _restoringCard;

    private static IEnumerable<MethodBase> TargetMethods()
    {
        yield return AccessTools.Method(typeof(CardModel), nameof(CardModel.FromSerializable));
        yield return AccessTools.Method(typeof(CardModel), "DowngradeInternal", [typeof(int)]);
    }

    private static Action<CardModel, bool> CreateUpgradeInvoker()
    {
        if (UpgradeMethod.GetParameters().Length == 1)
            return UpgradeMethod.CreateDelegate<Action<CardModel, bool>>();

        var upgradeWithoutSilent = UpgradeMethod.CreateDelegate<Action<CardModel>>();
        return (card, _) => upgradeWithoutSilent(card);
    }

    private static void ReplayUpgradeWithoutSilent(CardModel card) => ReplayUpgrade(card, false);

    internal static void ReplayUpgrade(CardModel card, bool silent)
    {
        CardModel? previous = _restoringCard;
        _restoringCard = card;
        try
        {
            InvokeUpgrade(card, silent);
        }
        finally
        {
            _restoringCard = previous;
        }
    }

    private static IEnumerable<CodeInstruction> Transpiler(
        IEnumerable<CodeInstruction> instructions, MethodBase original)
    {
        var replay = AccessTools.Method(typeof(PlanetUpgradeReplayPatch),
            UpgradeMethod.GetParameters().Length == 1 ? nameof(ReplayUpgrade) : nameof(ReplayUpgradeWithoutSilent));
        return PlanetUpgradePatch.ReplaceCall(instructions, UpgradeMethod, replay, original);
    }
}

[HarmonyPatch(typeof(CardModel), nameof(CardModel.Description), MethodType.Getter)]
internal static class LocalizationPatch
{
    static CardModel[] cards = 
    [
        ModelDb.Card<Cascade>(),
        ModelDb.Card<Malaise>(),
        ModelDb.Card<MultiCast>(),
        ModelDb.Card<Tempest>(),
        ModelDb.Card<Knockdown>(),
        ModelDb.Card<Loop>(),
        ModelDb.Card<Quietus>(),
        ModelDb.Card<Spinner>(),
    ];

    static void Postfix(CardModel __instance, ref LocString __result)
    {
        bool showExtraLevels = __instance.CurrentUpgradeLevel > 1 &&
            (__instance is Darkness || CreatedCardUpgradePatch.Creators.Contains(__instance.GetType()));
        if (!showExtraLevels && !cards.Contains(__instance.CanonicalInstance)) return;

        __result = new LocString("cards", $"PLANET_{__instance.Id.Entry}.description");
        if (__instance is Darkness darkness)
            __result.Add("TriggerCount", DarknessPatch.GetTriggerCount(darkness));
        else
            __result.Add(new DynamicVar("UpgradeAmount", __instance.CurrentUpgradeLevel));
    }
}
