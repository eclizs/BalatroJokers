using BalatroJokers.BalatroJokersCode.Powers;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Rooms;

namespace BalatroJokers.BalatroJokersCode.Relics;

[Pool(typeof(SharedRelicPool))]
public class JokerStencil() : BalatroJokersRelic
{
    public override RelicRarity Rarity => RelicRarity.Uncommon;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new("InitialPercentage", 50M),
        new("PercentageDecrease", 5m)
    ];
    
    public override Task AfterRoomEntered(AbstractRoom room) =>
        room is CombatRoom ? ApplyCombatPower(Owner.Creature) : Task.CompletedTask;

    public override Task AfterObtained() =>
        Owner.RunState.CurrentRoom is CombatRoom ? ApplyCombatPower(null) : Task.CompletedTask;

    private Task ApplyCombatPower(Creature? applier)
    {
        Flash();
        return PowerCmd.Apply<JokerStencilPower>(new ThrowingPlayerChoiceContext(),
            Owner.Creature, 1M, applier, null);
    }
}