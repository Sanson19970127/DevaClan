using System.Collections;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;

namespace DevaClan;

[HarmonyPatch(typeof(CombatManager), "CheckTriggerRelentless")]
internal static class AsuraMark
{
	private static IEnumerator Postfix(IEnumerator result, RoomState room, AllGameManagers ___allGameManagers)
	{
		ICoreGameManagers coreManagers = ___allGameManagers.GetCoreManagers();
		while (result.MoveNext())
		{
			yield return result.Current;
		}
		// Check after the native relentless update. On the first entry the enemy
		// may not carry the status until this coroutine has run.
		List<CharacterState> source = Plugin.Floor(room, Team.Type.Heroes | Team.Type.Monsters);
		if (Plugin.Has(coreManagers, "AsuraMark") && source.Any((CharacterState c) => c.HasStatusEffect("relentless")) && room.HasCharacters(Team.Type.Monsters) && (room.HasCharacters(Team.Type.Heroes) || room.HasOuterTrainBoss()) && BattleMemory.Active.Relentless.Add(room.GetRoomIndex()))
		{
			foreach (CharacterState item in Plugin.Floor(room))
			{
				item.AddStatusEffect(Plugin.KarmaId, 2);
			}
		}
	}
}
