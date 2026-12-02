using System.Collections;
using HarmonyLib;

namespace DevaClan;

[HarmonyPatch(typeof(TrainRoomAttachmentState), "ApplyToCharacter")]
internal static class AsuraArenaApplyGuard
{
	private static IEnumerator Postfix(IEnumerator result, TrainRoomAttachmentState __instance, CharacterState characterState)
	{
		if (!AsuraArenaFilter.Excludes(__instance, characterState))
		{
			while (result.MoveNext())
			{
				yield return result.Current;
			}
		}
	}
}

// Second gate: some boss spawn/room paths apply the attachment upgrade without
// going through ApplyToCharacter. Skip the Asura Arena upgrade for any boss.
[HarmonyPatch(typeof(CharacterState), "ApplyCardUpgrade")]
internal static class AsuraArenaUpgradeGuard
{
	private static bool Prefix(CharacterState __instance, TrainRoomAttachmentState sourceTrainRoomAttachment)
	{
		return sourceTrainRoomAttachment == null || !Plugin.Is(sourceTrainRoomAttachment.CardState, "AsuraArena") || !AsuraArenaFilter.IsBossLike(__instance);
	}
}
