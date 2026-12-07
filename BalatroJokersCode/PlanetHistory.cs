using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;

namespace BalatroJokers.BalatroJokersCode;

public static class PlanetHistory
{
    private static readonly SavedSpireField<Player, string> UsedPlanetIds =
        new(() => string.Empty, "BalatroJokers_UsedPlanetIds");

    internal static void Initialize() => _ = UsedPlanetIds;

    public static int GetUniquePlanetsUsed(Player player) => GetUsedIds(player).Length;

    internal static void RecordUse(Player player, ModelId planetId)
    {
        string id = planetId.Entry;
        string[] used = GetUsedIds(player);
        if (used.Contains(id, StringComparer.Ordinal)) return;

        UsedPlanetIds[player] = string.Join('\n', used.Append(id));
    }

    private static string[] GetUsedIds(Player player) =>
        UsedPlanetIds[player].Split('\n', StringSplitOptions.RemoveEmptyEntries);
}
