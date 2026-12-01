using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Orbs;

namespace BalatroJokers.BalatroJokersCode.Patches.UnlimitedUpgrades;

[HarmonyPatch]
internal static class SpinnerPatch
{
    private static MethodBase TargetMethod()
    {
        var onPlay = AccessTools.DeclaredMethod(typeof(Spinner), "OnPlay");
        var stateMachine = onPlay?.GetCustomAttribute<AsyncStateMachineAttribute>()
            ?? throw new InvalidOperationException("Could not find the async OnPlay method for Spinner.");
        return AccessTools.DeclaredMethod(stateMachine.StateMachineType, "MoveNext");
    }

    private static async Task ChannelGlass(PlayerChoiceContext choiceContext, Player player, Spinner card)
    {
        int count = card.CurrentUpgradeLevel;
        for (int i = 0; i < count; i++)
            await OrbCmd.Channel<GlassOrb>(choiceContext, player);
    }

    private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, MethodBase original)
    {
        var codes = instructions.ToList();
        var channel = SymbolExtensions.GetMethodInfo(() => OrbCmd.Channel<GlassOrb>(null!, null!));
        var owner = AccessTools.PropertyGetter(typeof(CardModel), nameof(CardModel.Owner));
        int index = codes.FindIndex(instruction => instruction.Calls(channel));
        if (index < 2 || !codes[index - 1].Calls(owner) || !codes[index - 2].IsLdloc())
            throw new InvalidOperationException($"Could not find Spinner's on-play Glass channel in {original.DeclaringType}.");

        var loadCard = codes[index - 2];
        codes[index].opcode = loadCard.opcode;
        codes[index].operand = loadCard.operand;
        var channelGlass = AccessTools.Method(typeof(SpinnerPatch), nameof(ChannelGlass));
        codes.Insert(index + 1, new CodeInstruction(OpCodes.Call, channelGlass));
        return codes;
    }
}
