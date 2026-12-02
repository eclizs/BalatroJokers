using BalatroJokers.BalatroJokersCode.Interfaces;
using BaseLib.Cards.Variables;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Potions;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Saves.Runs;

namespace BalatroJokers.BalatroJokersCode.Relics;

[Pool(typeof(SharedRelicPool))]
public class EightBall : BalatroJokersRelic, IChance, IPotionHandler
{
    private int _cardsPlayedThisTurn;
    private int _triggerCount;
    private bool _isActivating;
    
    public override RelicRarity Rarity => RelicRarity.Rare;
    
    public override bool ShowCounter => CombatManager.Instance.IsInProgress;

    public override int DisplayAmount => !IsActivating ? CardsPlayedThisTurn : DynamicVars.Cards.IntValue;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CardsVar(8),
        new DisplayVar<EightBall>("Numerator", r =>
        {
            var canonical = r.IsCanonical ? null : r;
            if (canonical == null) return r.GetNumerator(null).ToString();
            var player = canonical.IsCanonical ? null : canonical.Owner;
            return r.GetNumerator(player).ToString();
        }),
        new DynamicVar("Denominator", 4M),
        new RepeatVar(1)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => 
        [
            HoverTipFactory.Static(BalatroJokersHoverTips.Tarot),
            HoverTipFactory.Static(BalatroJokersHoverTips.Joker)
        ];
    
    [SavedProperty]
    private int CardsPlayedThisTurn
    {
        get => _cardsPlayedThisTurn;
        set
        {
            AssertMutable();
            if (_cardsPlayedThisTurn == value)
                return;
            _cardsPlayedThisTurn = value;
            UpdateDisplay();
        }
    }
    
    private bool IsActivating
    {
        get => _isActivating;
        set
        {
            AssertMutable();
            _isActivating = value;
            UpdateDisplay();
        }
    }

    private void UpdateDisplay()
    {
        if (IsActivating)
            Status = RelicStatus.Normal;
        else
            Status = _triggerCount < DynamicVars.Repeat.BaseValue && CardsPlayedThisTurn == DynamicVars.Cards.IntValue - 1 ? RelicStatus.Active : RelicStatus.Normal;
        InvokeDisplayAmountChanged();
    }

    public override Task AfterPotionUsed(PotionModel potion, Creature? target) => this.UpdatePotionHistory(potion, Owner);

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner != Owner || !CombatManager.Instance.IsInProgress)
            return;
        CardsPlayedThisTurn++;
        
        if (CardsPlayedThisTurn < DynamicVars.Cards.BaseValue) return;
        
        TaskHelper.RunSafely(DoActivateVisuals());
        if (_triggerCount < DynamicVars.Repeat.BaseValue && this.RollChance(Owner, DynamicVars["Denominator"].IntValue))
        {
            Flash();
            PotionProcureResult procure = await this.CreateTarot(Owner);
            _triggerCount++;
        }

        CardsPlayedThisTurn -= DynamicVars.Cards.IntValue;
    }

    public override Task AfterCombatEnd(CombatRoom _)
    {
        _triggerCount = 0;

        return Task.CompletedTask;
    }
    
    private async Task DoActivateVisuals()
    {
        IsActivating = true;
        await Cmd.Wait(1f);
        IsActivating = false;
    }
}