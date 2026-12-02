using System.Collections;
using HarmonyLib;

namespace DevaClan;

[HarmonyPatch(typeof(CharacterState), "OnSpawn")]
internal static class SpawnMemory
{
	private static IEnumerator Postfix(IEnumerator result, CharacterState __instance, AllGameManagers ___allGameManagers)
	{
		ICoreGameManagers g = ___allGameManagers.GetCoreManagers();
		if (__instance.GetTeamType() == Team.Type.Monsters && Plugin.KarmaId != null)
		{
			CardState spawnerCard = __instance.GetSpawnerCard();
			if (spawnerCard != null && BattleMemory.Active.Karma.TryGetValue(spawnerCard, out var value) && value > 0)
			{
				__instance.AddStatusEffect(Plugin.KarmaId, value, (CharacterState)null, allowModification: false);
			}
		}
		TemporaryMemory.Restore(__instance);
		while (result.MoveNext())
		{
			yield return result.Current;
		}
		BalanceRules.AfterSummon(__instance, g);
	}
}
