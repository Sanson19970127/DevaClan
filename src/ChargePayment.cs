using HarmonyLib;

namespace DevaClan;

[HarmonyPatch(typeof(CardManager), "PlayAnyCard")]
internal static class ChargePayment
{
	private static bool Prefix(CardState cardState, CharacterState characterThatActivatedAbility, RoomState roomThatActivatedAbility, AllGameManagers ___allGameManagers, ref bool __result, out int __state, ref CommonSelectionBehavior.SelectionError lastFailedEffectError)
	{
		ICoreGameManagers coreManagers = ___allGameManagers.GetCoreManagers();
		__state = ((characterThatActivatedAbility != null && characterThatActivatedAbility.GetTeamType() == Team.Type.Monsters) ? characterThatActivatedAbility.GetStatusEffectStacks("cooldown") : (ChargeAbilities.FindRoomAbility(roomThatActivatedAbility, cardState, coreManagers.GetSaveManager().PreviewMode)?.CurrentAbilityCooldown ?? 0));
		if (__state <= 0 || ChargeAbilities.CanPay(__state, coreManagers))
		{
			return true;
		}
		lastFailedEffectError = CommonSelectionBehavior.SelectionError.Cooldown;
		__result = false;
		return false;
	}

	private static void Postfix(bool __result, CardState cardState, int __state, AllGameManagers ___allGameManagers)
	{
		if (__result && __state > 0)
		{
			Plugin.Gain(___allGameManagers.GetCoreManagers(), -__state, cardState);
		}
	}
}
