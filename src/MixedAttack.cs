using HarmonyLib;

namespace DevaClan;

[HarmonyPatch(typeof(CardState), "GetTotalAttackDamage")]
internal static class MixedAttack
{
	private static void Postfix(CardState __instance, ref int __result)
	{
		__result += ChampionStats.Extra(__instance);
	}
}
