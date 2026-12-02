using UnityEngine;

namespace DevaClan;

internal static class ResetVisuals
{
	internal static void Show(CharacterState character)
	{
		if (character == null || character.IsDestroyed || !character.IsAlive)
		{
			return;
		}
		character.GetCharacterUI()?.DoColorFlash(0.45f, new Color(0.15f, 0.9f, 1f), null);
		character.ShowNotification("sanson.DevaClan_ResetFlash".Localize(), PopupNotificationUI.Source.General);
	}
}
