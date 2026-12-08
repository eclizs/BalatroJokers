using BalatroJokers.BalatroJokersCode.Powers;
using BalatroJokers.BalatroJokersCode.Relics;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace BalatroJokers.BalatroJokersCode.Powers;

public class JokerStencilPower() : BalatroJokersPower
{
    private decimal _currentAmount;

    private decimal CurrentAmount
    {
        get => _currentAmount;
        set
        {
            AssertMutable();
            _currentAmount = value;
            DynamicVars["CurrentAmount"].BaseValue = value;
        }
    }
    
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Single;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("CurrentAmount", CurrentAmount)];

    public override decimal ModifyDamageMultiplicative(Creature? target, decimal amount, ValueProp props, Creature? dealer,
        CardModel? cardSource, CardPlay? cardPlay)
    {
        if (!props.IsPoweredAttack() || cardSource is null || cardSource.Owner.Creature != Owner)
            return 1M;

        var vars = ModelDb.Relic<JokerStencil>().DynamicVars;
        int handCount = PileType.Hand.GetPile(cardSource.Owner).Cards.Count;
        decimal bonusPerCopy = vars["InitialPercentage"].BaseValue
                               - handCount * vars["PercentageDecrease"].BaseValue;
        
        CurrentAmount = bonusPerCopy;

        return 1M + Amount * bonusPerCopy / 100M;
    }
}