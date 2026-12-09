using BalatroJokers.BalatroJokersCode.Interfaces;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Potions;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Rooms;

namespace BalatroJokers.BalatroJokersCode.Relics;

[Pool(typeof(SharedRelicPool))]
public class Cartomancer() : BalatroJokersRelic, IPotionHandler
{
    public override RelicRarity Rarity =>
        RelicRarity.Rare;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("PotionAmount", 1M)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.Static(BalatroJokersHoverTips.Tarot),
        HoverTipFactory.Static(BalatroJokersHoverTips.Joker)
    ];

    public override async Task AfterRoomEntered(AbstractRoom room)
    {
        if (room.RoomType != RoomType.Elite)
            return;

        Flash();
        PotionProcureResult procure = await this.CreateTarot(Owner);
    }
}