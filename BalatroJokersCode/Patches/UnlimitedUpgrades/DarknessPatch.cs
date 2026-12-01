using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using HarmonyLib;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;

namespace BalatroJokers.BalatroJokersCode.Patches.UnlimitedUpgrades;

[HarmonyPatch]
internal static class DarknessPatch
{
    private static MethodBase TargetMethod()
    {
        var onPlay = AccessTools.DeclaredMethod(typeof(Darkness), "OnPlay");
        var stateMachine = onPlay?.GetCustomAttribute<AsyncStateMachineAttribute>()
            ?? throw new InvalidOperationException("Could not find the async OnPlay method for Darkness.");
        return AccessTools.DeclaredMethod(stateMachine.StateMachineType, "MoveNext");
    }

    internal static int GetTriggerCount(Darkness card) => 1 + card.CurrentUpgradeLevel;

    private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        var codes = instructions.ToList();
        var isUpgraded = AccessTools.PropertyGetter(typeof(CardModel), nameof(CardModel.IsUpgraded));
        var getTriggerCount = AccessTools.Method(typeof(DarknessPatch), nameof(GetTriggerCount));

        for (int i = 1; i < codes.Count - 5; i++)
        {
            var loadCard = codes[i - 1];
            var upgradedBranch = codes[i + 1];
            var upgradedCount = codes[i + 4];
            var storeCount = codes[i + 5];
            if (!loadCard.IsLdloc() || !codes[i].Calls(isUpgraded) ||
                (upgradedBranch.opcode != OpCodes.Brtrue && upgradedBranch.opcode != OpCodes.Brtrue_S) ||
                upgradedBranch.operand is not Label upgradedLabel || !upgradedCount.labels.Contains(upgradedLabel) ||
                !codes[i + 2].LoadsConstant(1) || !upgradedCount.LoadsConstant(2) ||
                codes[i + 3].operand is not Label storeLabel || !storeCount.labels.Contains(storeLabel) ||
                storeCount.opcode != OpCodes.Stfld)
                continue;

            upgradedCount.opcode = loadCard.opcode;
            upgradedCount.operand = loadCard.operand;
            codes.Insert(i + 5, new CodeInstruction(OpCodes.Call, getTriggerCount));
            return codes;
        }

        throw new InvalidOperationException("Could not find the Darkness passive trigger count.");
    }
}

[HarmonyPatch(typeof(CardModel), nameof(CardModel.Description), MethodType.Getter)]
internal static class DarknessDescriptionPatch
{
    private static void Postfix(CardModel __instance, ref LocString __result)
    {
        if (__instance is not Darkness darkness || darkness.CurrentUpgradeLevel <= 1)
            return;

        __result = new LocString("cards", "PLANET_DARKNESS.description");
        var variables = new DynamicVarSet([new DynamicVar("TriggerCount", DarknessPatch.GetTriggerCount(darkness))]);
        variables.AddTo(__result);
    }
}
