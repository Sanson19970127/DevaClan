using System.Collections;

using System.Collections.Generic;

using HarmonyLib;



namespace DevaClan;



// If a boss enters a room that already received Asura Arena, remove the

// arena upgrade from the non-boss enemies. Otherwise their relentless status

// can start an early relentless combat before the boss's own phase.

[HarmonyPatch(typeof(CharacterState), "OnSpawn")]

internal static class AsuraArenaBossEntry

{

	private static IEnumerator Postfix(IEnumerator result, CharacterState __instance)

	{

		while (result.MoveNext())

		{

			yield return result.Current;

		}

		if (!AsuraArenaFilter.IsBossLike(__instance))

		{

			yield break;

		}

		RoomState room = __instance.GetCurrentRoom();

		if (room == null || !Plugin.Upgrades.TryGetValue("AsuraArenaUpgrade", out var arenaUpgrade) || arenaUpgrade == null)

		{

			yield break;

		}

		List<CharacterState> monsters = new List<CharacterState>();

		room.AddCharactersToList(monsters, Team.Type.Monsters);

		foreach (CharacterState monster in monsters)

		{

			if (monster == null || monster == __instance || AsuraArenaFilter.IsBossLike(monster))

			{

				continue;

			}

			if (monster.HasUpgrade(arenaUpgrade))

			{

				CardUpgradeState arena = new CardUpgradeState();

				arena.Setup(arenaUpgrade);

				yield return monster.RemoveCardUpgrade(arena);

			}

			if (!AsuraArenaFilter.HasNativeRelentless(monster))

			{

				int stacks = monster.GetStatusEffectStacks("relentless");

				if (stacks > 0)

				{

					monster.RemoveStatusEffect("relentless", stacks, allowModification: false);

				}

			}

		}

	}

}

