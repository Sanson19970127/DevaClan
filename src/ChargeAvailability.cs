using HarmonyLib;

namespace DevaClan;

[HarmonyPatch(typeof(CharacterState), "GetUnitAbilityAvailability")]
internal static class ChargeAvailability
{
	private static void Postfix(CharacterState __instance, CombatManager combatManager, AllGameManagers ___allGameManagers, ref CharacterState.UnitAbilityAvailability __result)
	{
		if (__result == CharacterState.UnitAbilityAvailability.Cooldown && !(combatManager == null) && !combatManager.IsPlacementPhase)
		{
			ICoreGameManagers coreManagers = ___allGameManagers.GetCoreManagers();
			if (__instance.GetTeamType() == Team.Type.Monsters && ChargeAbilities.CanPay(__instance.GetStatusEffectStacks("cooldown"), coreManagers) && (coreManagers.GetCardManager().GetBelowHandSize() || __instance.GetUnitAbilityCardState().CanBePlayedWhenHandFull()))
			{
				__result = CharacterState.UnitAbilityAvailability.CanActivate;
			}
		}
	}
}
