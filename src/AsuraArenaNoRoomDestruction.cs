using HarmonyLib;

namespace DevaClan;

[HarmonyPatch(typeof(CharacterState), "CanDestroyRoom")]
internal static class AsuraArenaNoRoomDestruction
{
	private static void Postfix(CharacterState __instance, ref bool __result)
	{
		if (__result && AsuraArenaFilter.BlocksRoomDestruction(__instance))
		{
			__result = false;
		}
	}
}
