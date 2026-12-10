using BaseLib.Hooks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Rooms;

namespace BalatroJokers.BalatroJokersCode.Relics;

[Pool(typeof(SharedRelicPool))]
public class Stuntman() : BalatroJokersRelic, IMaxHandSizeModifier
{
    public override RelicRarity Rarity =>
        RelicRarity.Shop;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<DexterityPower>(3M), new CardsVar(3)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<DexterityPower>()];

    public override async Task AfterRoomEntered(AbstractRoom room)
    {
        if (room is not CombatRoom) return;
        
        Flash();
        DexterityPower? dexterityPower = await PowerCmd.Apply<DexterityPower>(new ThrowingPlayerChoiceContext(),
            Owner.Creature, DynamicVars.Dexterity.BaseValue, null, null);
    }

    public override async Task AfterObtained()
    {
        if (!CombatManager.Instance.IsInProgress) return;
        
        Flash();
        DexterityPower? dexterityPower = await PowerCmd.Apply<DexterityPower>(new ThrowingPlayerChoiceContext(),
            Owner.Creature, DynamicVars.Dexterity.BaseValue, null, null);
    }

    public int ModifyMaxHandSize(Player player, int currentMaxHandSize)
    {
        return Math.Max(0, currentMaxHandSize - DynamicVars.Cards.IntValue);
    }
}