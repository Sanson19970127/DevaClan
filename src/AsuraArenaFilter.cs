using System;
using System.Collections.Generic;
using System.Linq;

namespace DevaClan;

internal static class AsuraArenaFilter
{
	internal static bool IsBossLike(CharacterState character)
	{
		if (character == null)
		{
			return false;
		}
		if (character.IsAnyBoss() || character.IsCompanionBoss() || character.IsOuterTrainBoss() || character.IsTrueFinalBoss() || character.IsMiniboss())
		{
			return true;
		}
		CharacterData sourceCharacterData = character.GetSourceCharacterData();
		if (sourceCharacterData == null)
		{
			return false;
		}
		try
		{
			if (sourceCharacterData.GetBossActionData() != null && sourceCharacterData.GetBossActionData().Count > 0)
			{
				return true;
			}
			var subtypes = sourceCharacterData.GetSubtypes();
			return subtypes != null && subtypes.Any((SubtypeData s) => s != null && s.Key != null && s.Key.Contains("Boss"));
		}
		catch
		{
			// Inert test doubles have no SubtypeManager; real units do.
			return false;
		}
	}

	internal static bool HasNativeRelentless(CharacterState character)
	{
		CharacterData data = character?.GetSourceCharacterData();
		StatusEffectStackData[] starting = data?.GetStartingStatusEffects();
		return starting != null && starting.Any((StatusEffectStackData s) => s.statusId == "relentless" && s.count > 0);
	}

	internal static bool RoomHasBoss(CharacterState character)
	{
		RoomState room = character?.GetCurrentRoom();
		if (room == null)
		{
			return false;
		}
		try
		{
			if (room.HasOuterTrainBoss())
			{
				return true;
			}
			List<CharacterState> characters = new List<CharacterState>();
			room.AddCharactersToList(characters, Team.Type.Heroes | Team.Type.Monsters);
			return characters.Any(IsBossLike);
		}
		catch
		{
			// Inert test rooms do not have a room manager.
			return false;
		}
	}

	internal static bool RoomHasArena(CharacterState character)
	{
		RoomState room = character?.GetCurrentRoom();
		try
		{
			return room != null && room.Attachments.Any((TrainRoomAttachmentState a) => Plugin.Is(a?.CardState, "AsuraArena"));
		}
		catch
		{
			return false;
		}
	}

	internal static bool HasArenaUpgrade(CharacterState character)
	{
		if (character == null || !Plugin.Upgrades.TryGetValue("AsuraArenaUpgrade", out var upgrade) || upgrade == null)
		{
			return false;
		}
		return character.HasUpgrade(upgrade);
	}

	internal static bool BlocksRoomDestruction(CharacterState character)
	{
		if (character == null)
		{
			return false;
		}
		if (!IsBossLike(character))
		{
			return ArenaRelentlessOnly(character);
		}
		if (HasNativeRelentless(character))
		{
			return false;
		}
		return HasArenaUpgrade(character) || (RoomHasArena(character) && character.HasStatusEffect("relentless"));
	}

	internal static bool Excludes(TrainRoomAttachmentState attachment, CharacterState character)
	{
		if (Plugin.Is(attachment?.CardState, "AsuraArena") && character != null)
		{
			if (IsBossLike(character))
			{
				return true;
			}
			// A boss room must never receive the arena's relentless package:
			// otherwise a non-boss enemy can start an early relentless combat
			// and let the boss destroy the floor before its scripted phase.
			return character.GetTeamType() == Team.Type.Monsters && RoomHasBoss(character);
		}
		return false;
	}

	internal static bool ArenaRelentlessOnly(CharacterState character)
	{
		if (character == null || IsBossLike(character) || !Plugin.Upgrades.TryGetValue("AsuraArenaUpgrade", out var value) || !character.HasUpgrade(value))
		{
			return false;
		}
		return !HasNativeRelentless(character);
	}
}
