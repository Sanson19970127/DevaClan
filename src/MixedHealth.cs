using HarmonyLib;

namespace DevaClan;

[HarmonyPatch(typeof(CardState), "GetHealth")]
internal static class MixedHealth
{
	private static void Postfix(CardState __instance, ref float __result)
	{
		__result += ChampionStats.Extra(__instance);
	}
}
