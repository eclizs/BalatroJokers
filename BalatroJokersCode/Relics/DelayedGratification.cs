using BalatroJokers.BalatroJokersCode.Relics;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Rooms;

namespace BalatroJokers.BalatroJokersCode.Relics;

[Pool(typeof(SharedRelicPool))]
public class DelayedGratification() : BalatroJokersRelic
{
    private int _discardPileCount;

    private int DiscardPileCount
    {
        get => _discardPileCount;
        set
        {
            AssertMutable();
            _discardPileCount = value;
        }
    }
    
    public override RelicRarity Rarity =>
        RelicRarity.Uncommon;

    public override Task AfterCombatEnd(CombatRoom room)
    {
        DiscardPileCount = PileType.Discard.GetPile(Owner).Cards.Count;
        return Task.CompletedTask;
    }

    public override bool TryModifyRewards(Player player, List<Reward> rewards, AbstractRoom? room)
    {
        if (player != Owner || room == null || !room.RoomType.IsCombatRoom())
            return false;
        rewards.Add(new GoldReward(DiscardPileCount, player));
        return true;
    }

    public override Task AfterModifyingRewards()
    {
        Flash();
        return Task.CompletedTask;
    }
}
