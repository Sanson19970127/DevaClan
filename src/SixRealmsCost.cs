using System;
using HarmonyLib;

namespace DevaClan;

[HarmonyPatch(typeof(CardState), "GetCost")]
internal static class SixRealmsCost
{
	private static void Postfix(CardState __instance, ref int __result)
	{
		if (Plugin.Is(__instance, "SixRealms") && BattleMemory.Active.Discounts.TryGetValue(__instance, out var value))
		{
			__result = Math.Max(0, __result - value);
		}
	}
}
