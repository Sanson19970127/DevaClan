using System;
using HarmonyLib;

namespace DevaClan;

[HarmonyPatch(typeof(UnitAbilityUIState), "Create", new Type[]
{
	typeof(CharacterState),
	typeof(CombatManager)
})]
internal static class ChargeAbilityDisplayState
{
	private static void Postfix(CharacterState characterState, ref UnitAbilityUIState __result)
	{
		if (__result.abilityAvailability == CharacterState.UnitAbilityAvailability.CanActivate && characterState != null)
		{
			int statusEffectStacks = characterState.GetStatusEffectStacks("cooldown");
			if (statusEffectStacks > 0)
			{
				__result = UnitAbilityUIState.Create(__result.abilityAvailability, setHasCooldown: true, statusEffectStacks, setIsSilenced: false);
			}
		}
	}
}
