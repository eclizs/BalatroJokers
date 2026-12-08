using BalatroJokers.BalatroJokersCode.Powers;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Saves.Runs;

namespace BalatroJokers.BalatroJokersCode.Relics;

[Pool(typeof(SharedRelicPool))]
public class Madness() : BalatroJokersRelic
{
    private int _powerAmount = 10;
    
    private string _lastDestroyedRelicName;
    
    private string? _destroyedRelicList;

    public override RelicRarity Rarity => RelicRarity.Shop;
    
    [SavedProperty]
    private int PowerAmount
    {
        get => this._powerAmount;
        set
        {
            this.AssertMutable();
            _powerAmount = value;
            DynamicVars["MadnessPower"].BaseValue = value;
        }
    }
    
    [SavedProperty]
    private string LastDestroyedRelicName
    {
        get => this._lastDestroyedRelicName;
        set
        {
            AssertMutable();
            this._lastDestroyedRelicName = value;
        }
    }

    [SavedProperty]
    private string? DestroyedRelicList
    {
        get => this._destroyedRelicList;
        set
        {
            this.AssertMutable();
            this._destroyedRelicList = value;
        }
    }
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips
    {
        get
        {
            if (string.IsNullOrEmpty(DestroyedRelicList))
                return [];

            LocString description = new("relics", "BALATROJOKERS-MADNESS.destroyedRelic");
            description.Add("RelicList", DestroyedRelicList);
            return [new HoverTip(description)];
        }
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<MadnessPower>(this.PowerAmount),
        new DynamicVar("AdditionalPercentage", 10M)
    ];
    
    public override async Task AfterCombatVictory(CombatRoom room)
    {
        if (room.RoomType != RoomType.Elite)
            return;
        
        this.PowerAmount += this.DynamicVars["AdditionalPercentage"].IntValue;
        
        RelicModel? relicToRemove;
        int i = 0;
        do
        {
            relicToRemove = Owner.RunState.Rng.Niche.NextItem(Owner.Relics);
            if (relicToRemove == null || Owner.Relics.Count <= 2) return;
            if (i++ >= 20) return;
        } while (relicToRemove == this || relicToRemove.Rarity == RelicRarity.Starter);

        this.LastDestroyedRelicName = relicToRemove.Title.GetFormattedText();
        this.DestroyedRelicList += "- [gold]" + this.LastDestroyedRelicName + "[/gold]\n";
        
        await RelicCmd.Remove(relicToRemove);
        this.Flash();
    }

    public override Task AfterRoomEntered(AbstractRoom room) =>
        room is CombatRoom ? ApplyCombatPower(Owner.Creature) : Task.CompletedTask;

    public override Task AfterObtained() =>
        Owner.RunState.CurrentRoom is CombatRoom ? ApplyCombatPower(null) : Task.CompletedTask;

    private Task ApplyCombatPower(Creature? applier)
    {
        Flash();
        return PowerCmd.Apply<MadnessPower>(new ThrowingPlayerChoiceContext(),
            Owner.Creature, DynamicVars["MadnessPower"].BaseValue, applier, null);
    }
}
