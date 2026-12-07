using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Potions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.PotionPools;

namespace BalatroJokers.BalatroJokersCode.Potions.Tarot;

[Pool(typeof(SharedPotionPool))]
public class TheFool() : BalatroJokersTarotPotion
{
    private List<IHoverTip> _extraHoverTips = 
    [
        HoverTipFactory.Static(BalatroJokersHoverTips.Tarot),
        HoverTipFactory.Static(BalatroJokersHoverTips.Planet),
        HoverTipFactory.Static(BalatroJokersHoverTips.Joker)
    ];
    
    public override PotionRarity Rarity => PotionRarity.Token;
    public override PotionUsage Usage => PotionUsage.AnyTime;
    public override TargetType TargetType => TargetType.Self;

    public override IEnumerable<IHoverTip> ExtraHoverTips => _extraHoverTips;

    internal PotionModel? GetCopyTarget()
    {
        if (IsCanonical || Owner is not { } player) return null;

        var id = TarotHistory.LastUsed[player];
        return id == ModelId.none ? null : ModelDb.GetByIdOrNull<PotionModel>(id);
    }

    protected override async Task OnUse(PlayerChoiceContext choiceContext, Creature? target)
    {
        if (GetCopyTarget() is { } potion)
            await PotionCmd.TryToProcure(potion.ToMutable(), Owner);
    }
}
