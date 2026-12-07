using BalatroJokers.BalatroJokersCode.Potions;
using BalatroJokers.BalatroJokersCode.Powers;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Saves.Runs;

namespace BalatroJokers.BalatroJokersCode.Relics;

[Pool(typeof(SharedRelicPool))]
public class Constellation() : BalatroJokersRelic
{
    private int _powerAmount = 10;
    
    public override RelicRarity Rarity =>
        RelicRarity.Uncommon;
    
    [SavedProperty]
    private int PowerAmount
    {
        get => this._powerAmount;
        set
        {
            this.AssertMutable();
            _powerAmount = value;
            DynamicVars["ConstellationPower"].BaseValue = value;
        }
    }

    protected override bool IsAllowedInternal(IRunState runState)
    {
        return !IsLateInAct3(runState);
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<ConstellationPower>(this.PowerAmount),
        new DynamicVar("AdditionalPercentage", 5M)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.Static(BalatroJokersHoverTips.Planet)];

    public override async Task AfterPotionUsed(PotionModel potion, Creature? target)
    {
        if (potion is not BalatroJokersPlanetPotion || target?.Player != Owner) return;
        
        PowerAmount += DynamicVars["AdditionalPercentage"].IntValue;
        
        if (CombatManager.Instance.IsInProgress)
        {
            ConstellationPower? constellationPower = await PowerCmd.Apply<ConstellationPower>(new ThrowingPlayerChoiceContext(),
                this.Owner.Creature, (Decimal)this.DynamicVars["AdditionalPercentage"].IntValue, this.Owner.Creature, null);
        }

        Flash();
    }

    public override async Task AfterRoomEntered(AbstractRoom room)
    {
        if (room is not CombatRoom)
            return;
        this.Flash();
        ConstellationPower? constellationPower = await PowerCmd.Apply<ConstellationPower>(new ThrowingPlayerChoiceContext(),
            this.Owner.Creature, (Decimal)this.DynamicVars["ConstellationPower"].IntValue, this.Owner.Creature, null);
    }
}