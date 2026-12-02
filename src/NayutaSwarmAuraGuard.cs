using System;
using HarmonyLib;

namespace DevaClan;

// Reset creates a fresh CharacterState. Conductor's enchant aura may then try to
// add the swarm aura again, even if the reset preserved the old status. Keep the
// aura non-stacking: one application per unit, no matter how often it is reset.
[HarmonyPatch(typeof(CharacterState), "AddStatusEffect", new Type[]
{
	typeof(string),
	typeof(int),
	typeof(CharacterState.AddStatusEffectParams),
	typeof(CharacterState),
	typeof(bool),
	typeof(bool),
	typeof(bool),
	typeof(bool),
	typeof(bool)
})]
internal static class NayutaSwarmAuraGuard
{
	private static bool Prefix(CharacterState __instance, string statusId)
	{
		if (__instance == null || string.IsNullOrEmpty(statusId))
		{
			return true;
		}
		if (statusId.IndexOf("NayutaSwarmAura", StringComparison.OrdinalIgnoreCase) < 0)
		{
			return true;
		}
		return __instance.GetStatusEffectStacks(statusId) <= 0;
	}
}
