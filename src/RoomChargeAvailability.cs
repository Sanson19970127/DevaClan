using HarmonyLib;

namespace DevaClan;

[HarmonyPatch(typeof(RoomAbilitySelectionBehaviour), "GetCurrentAbilityAvailability")]
internal static class RoomChargeAvailability
{
	private static void Prefix(TrainRoomAttachmentState ___selectedRoomAttachmentState, ref CharacterState.UnitAbilityAvailability __result)
	{
		if (___selectedRoomAttachmentState != null && ___selectedRoomAttachmentState.IsActive && ___selectedRoomAttachmentState.TrainSide == Team.Type.Monsters && ___selectedRoomAttachmentState.CurrentAbilityCooldown > 0 && ChargeAbilities.CanPayCurrent(___selectedRoomAttachmentState.CurrentAbilityCooldown))
		{
			__result = CharacterState.UnitAbilityAvailability.CanActivate;
		}
	}

	private static void Postfix(TrainRoomAttachmentState ___selectedRoomAttachmentState, ref CharacterState.UnitAbilityAvailability __result)
	{
		if (__result == CharacterState.UnitAbilityAvailability.Cooldown && ___selectedRoomAttachmentState != null && ___selectedRoomAttachmentState.TrainSide == Team.Type.Monsters && ___selectedRoomAttachmentState.IsActive)
		{
			ICoreGameManagers g = AllGameManagers.Instance?.GetCoreManagers();
			if (ChargeAbilities.CanPay(___selectedRoomAttachmentState.CurrentAbilityCooldown, g))
			{
				__result = CharacterState.UnitAbilityAvailability.CanActivate;
			}
		}
	}
}
