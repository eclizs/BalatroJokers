using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using HarmonyLib;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;

namespace BalatroJokers.BalatroJokersCode.Patches;

[HarmonyPatch]
internal static class XCostUpgradePatch
{
    private static IEnumerable<MethodBase> TargetMethods()
    {
        Type[] cards = [typeof(Cascade), typeof(Malaise), typeof(MultiCast), typeof(Tempest)];
        foreach (Type card in cards)
        {
            var onPlay = AccessTools.DeclaredMethod(card, "OnPlay");
            var stateMachine = onPlay?.GetCustomAttribute<AsyncStateMachineAttribute>()
                ?? throw new InvalidOperationException($"Could not find the async OnPlay method for {card.Name}.");
            yield return AccessTools.DeclaredMethod(stateMachine.StateMachineType, "MoveNext");
        }
    }

    private static IEnumerable<CodeInstruction> Transpiler(
        IEnumerable<CodeInstruction> instructions, MethodBase original)
    {
        var codes = instructions.ToList();
        var resolveX = AccessTools.Method(typeof(CardModel), "ResolveEnergyXValue");
        var isUpgraded = AccessTools.PropertyGetter(typeof(CardModel), nameof(CardModel.IsUpgraded));
        var upgradeLevel = AccessTools.PropertyGetter(typeof(CardModel), nameof(CardModel.CurrentUpgradeLevel));

        for (int i = 0; i < codes.Count - 4; i++)
        {
            var loadCard = codes[i + 2];
            var branch = codes[i + 4];
            if (!codes[i].Calls(resolveX) || !loadCard.IsLdloc() || !codes[i + 3].Calls(isUpgraded) ||
                (branch.opcode != OpCodes.Brfalse && branch.opcode != OpCodes.Brfalse_S) ||
                branch.operand is not Label resumeLabel)
                continue;

            int resumeIndex = codes.FindIndex(i + 5, instruction => instruction.labels.Contains(resumeLabel));
            if (resumeIndex < i + 9)
                continue;

            var initialStore = codes[i + 1];
            var incrementedStore = codes[resumeIndex - 1];
            int bonusIndex = resumeIndex - 3;
            if (initialStore.opcode != incrementedStore.opcode ||
                !Equals(initialStore.operand, incrementedStore.operand) ||
                !codes[bonusIndex].LoadsConstant(1) || codes[bonusIndex + 1].opcode != OpCodes.Add)
                continue;

            codes[bonusIndex].opcode = loadCard.opcode;
            codes[bonusIndex].operand = loadCard.operand;
            codes.Insert(bonusIndex + 1, new CodeInstruction(OpCodes.Call, upgradeLevel));
            return codes;
        }

        throw new InvalidOperationException($"Could not find the X-cost upgrade increment in {original.DeclaringType}.");
    }
}

[HarmonyPatch(typeof(CardModel), nameof(CardModel.Description), MethodType.Getter)]
internal static class XCostLocalizationPatch
{
    static CardModel[] cards = 
        [
            ModelDb.Card<Cascade>(),
            ModelDb.Card<Malaise>(),
            ModelDb.Card<MultiCast>(),
            ModelDb.Card<Tempest>()
        ];

    static void Postfix(CardModel __instance, ref object __result)
    {
        if (!cards.Contains(__instance.CanonicalInstance)) return;
        
        DynamicVarSet dynamicVarSet = new DynamicVarSet([new DynamicVar("UpgradeAmount", __instance.CurrentUpgradeLevel)]);
        __result = new LocString("cards", $"PLANET_{__instance.Id.Entry}.description");
            
        dynamicVarSet.AddTo((LocString)__result);
    }
}
