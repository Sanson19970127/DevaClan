using HarmonyLib;
using UnityEngine.UI;

namespace DevaClan;

[HarmonyPatch(typeof(TrainRoomAttachmentDisplay), "RefreshDisplay")]
internal static class RoomChargeVisuals
{
	private static void Postfix(TrainRoomAttachmentDisplay __instance, Image ___previewIcon)
	{
		if (!SaveManager.IsInUndoModeStatic && (!(___previewIcon != null) || !___previewIcon.gameObject.activeSelf))
		{
			TrainRoomAttachmentState attachmentState = __instance.GetAttachmentState();
			ICoreGameManagers coreGameManagers = AllGameManagers.Instance?.GetCoreManagers();
			if (attachmentState != null && attachmentState.HasRoomAbility && attachmentState.IsActive && attachmentState.TrainSide == Team.Type.Monsters && coreGameManagers != null && !coreGameManagers.GetSaveManager().PreviewMode && !coreGameManagers.GetCombatManager().IsPlacementPhase && ChargeAbilities.CanPay(attachmentState.CurrentAbilityCooldown, coreGameManagers))
			{
				__instance.AbilityUi?.Set(UnitAbilityUIState.Create(CharacterState.UnitAbilityAvailability.CanActivate, setHasCooldown: true, attachmentState.CurrentAbilityCooldown, setIsSilenced: false));
			}
		}
	}
}
