using System.Linq;
using HarmonyLib;

namespace DevaClan;

// X-cost cards use the XCost stat, while normal cost-reduction stones only set
// CostReduction. Native X-cost effects convert the latter into the former; apply
// the same conversion for Deva Spike without touching the card-upgrade filter.
[HarmonyPatch(typeof(CardState), "GetLastPlayedCost")]
internal static class DevaSpikeXCost
{
	private static void Postfix(CardState __instance, ref int __result)
	{
		if (!Plugin.Is(__instance, "DevaSpike"))
		{
			return;
		}
		var upgrades = __instance.GetCardStateModifiers().GetCardUpgrades()
			.Concat(__instance.GetTemporaryCardStateModifiers().GetCardUpgrades());
		int costReduction = upgrades.Sum((CardUpgradeState u) => u.GetCostReduction());
		int xReduction = upgrades.Sum((CardUpgradeState u) => u.GetXCostReduction());
		if (costReduction > 0 && xReduction == 0)
		{
			__result += costReduction;
		}
	}
}
