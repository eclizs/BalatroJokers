using BalatroJokers.BalatroJokersCode.Relics;
using BaseLib.Abstracts;
using BaseLib.Extensions;
using Godot;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace BalatroJokers.BalatroJokersCode.Powers;

public class MysticSummitStrengthPower() : CustomTemporaryPowerModelWrapper<MysticSummit, StrengthPower>
{
    public override string CustomBigIconPath
    {
        get
        {
            var path = Path.Join(MainFile.ResPath, "images", "powers", "big", $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png");
            return ResourceLoader.Exists(path) ? path : null;
        }
    }

    public override string CustomPackedIconPath
    {
        get
        {
            var path = Path.Join(MainFile.ResPath, "images", "powers", $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png");
            return ResourceLoader.Exists(path) ? path : null;
        }
    }
}