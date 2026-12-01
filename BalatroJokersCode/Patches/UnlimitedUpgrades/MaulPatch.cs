using System.Reflection.Emit;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Nodes.CommonUi;

namespace BalatroJokers.BalatroJokersCode.Patches.UnlimitedUpgrades;

[HarmonyPatch(typeof(Claws), "CreateMaulFromOriginal")]
internal static class MaulTransformPatch
{
    private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        var codes = instructions.ToList();
        var upgradeInternal = PlanetUpgradeReplayPatch.UpgradeMethod;
        var upgradeCommand = AccessTools.Method(typeof(CardCmd), nameof(CardCmd.Upgrade),
            [typeof(CardModel), typeof(CardPreviewStyle)]);
        var topUp = AccessTools.Method(typeof(MaulTransformPatch), nameof(TopUpToOriginalLevel));

        int patchedCalls = 0;
        for (int i = 0; i < codes.Count; i++)
        {
            int argumentCount;
            if (codes[i].Calls(upgradeInternal))
                argumentCount = upgradeInternal.GetParameters().Length + 1;
            else if (codes[i].Calls(upgradeCommand))
                argumentCount = 2;
            else
                continue;

            if (i < argumentCount || !codes[i - argumentCount].IsLdloc())
                throw new InvalidOperationException("Could not find the Maul card before the upgrade call.");

            var loadMaul = codes[i - argumentCount];
            codes.InsertRange(i + 1,
            [
                new CodeInstruction(loadMaul.opcode, loadMaul.operand),
                new CodeInstruction(OpCodes.Ldarg_1),
                new CodeInstruction(OpCodes.Ldarg_2),
                new CodeInstruction(OpCodes.Call, topUp)
            ]);
            patchedCalls++;
            i += 4;
        }

        if (patchedCalls != 2)
            throw new InvalidOperationException("Could not find both Maul upgrade paths.");

        return codes;
    }

    private static void TopUpToOriginalLevel(CardModel maul, CardModel original, bool forPreview)
    {
        if (!maul.IsUpgraded)
            return;

        int remaining = original.CurrentUpgradeLevel - maul.CurrentUpgradeLevel;
        if (remaining <= 0)
            return;

        for (int i = 0; i < remaining; i++)
            PlanetUpgradeReplayPatch.ReplayUpgrade(maul, silent: true);

        if (!forPreview)
            maul.FinalizeUpgradeInternal();
    }
}
