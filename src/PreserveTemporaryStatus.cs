using System;
using HarmonyLib;

namespace DevaClan;

[HarmonyPatch(typeof(CharacterState), "RemoveStatusEffect", new Type[]
{
	typeof(string),
	typeof(int),
	typeof(CharacterState.RemoveStatusEffectParams),
	typeof(bool)
})]
internal static class PreserveTemporaryStatus
{
	private static bool Prefix(CharacterState __instance, string statusId)
	{
		if (!string.Equals(statusId, Effects.TemporaryId, StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		TemporaryMemory.Remember(__instance);
		return false;
	}
}
