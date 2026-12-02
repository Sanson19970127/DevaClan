using HarmonyLib;

namespace DevaClan;

[HarmonyPatch(typeof(TrainRoomAttachmentState), "ShouldIgnoreCharacter")]
internal static class AsuraArenaIgnoreBosses
{
	private static void Postfix(TrainRoomAttachmentState __instance, CharacterState characterState, ref bool __result)
	{
		if (AsuraArenaFilter.Excludes(__instance, characterState))
		{
			__result = true;
		}
	}
}
