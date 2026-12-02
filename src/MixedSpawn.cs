using System.Collections;
using HarmonyLib;

namespace DevaClan;

[HarmonyPatch(typeof(CharacterState), "Setup")]
internal static class MixedSpawn
{
	private static IEnumerator Postfix(IEnumerator result, CharacterState __instance)
	{
		while (result.MoveNext())
		{
			yield return result.Current;
		}
		int num = ChampionStats.Extra(__instance.GetSpawnerCard());
		if (num > 0)
		{
			__instance.BuffDamage(num);
			__instance.SetHealth(__instance.GetHP() + num, __instance.GetMaxHP() + num);
		}
	}
}
