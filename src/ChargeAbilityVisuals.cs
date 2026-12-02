using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;

namespace DevaClan;

[HarmonyPatch(typeof(UnitAbilityUI), "Set")]
internal static class ChargeAbilityVisuals
{
	private static readonly Dictionary<Graphic, Color> OriginalColors = new Dictionary<Graphic, Color>();

	private static readonly Color ChargeReadyTint = new Color(0.25f, 0.85f, 1f, 1f);

	internal static bool UsesChargeVisual(UnitAbilityUIState state)
	{
		if (state.abilityAvailability == CharacterState.UnitAbilityAvailability.CanActivate && state.hasCooldown && state.cooldown > 0)
		{
			return !state.isSilenced;
		}
		return false;
	}

	private static void Prefix(ref UnitAbilityUIState state, out bool __state)
	{
		__state = UsesChargeVisual(state);
		if (__state)
		{
			state = UnitAbilityUIState.Create(CharacterState.UnitAbilityAvailability.Cooldown, setHasCooldown: true, state.cooldown, setIsSilenced: false);
		}
	}

	private static void Postfix(Transform ___unitAbilityInactive, bool __state)
	{
		if (___unitAbilityInactive == null)
		{
			return;
		}
		Graphic[] array = OriginalColors.Keys.Where((Graphic g) => g == null).ToArray();
		foreach (Graphic key in array)
		{
			OriginalColors.Remove(key);
		}
		Image[] componentsInChildren = ___unitAbilityInactive.GetComponentsInChildren<Image>(includeInactive: true);
		foreach (Image image in componentsInChildren)
		{
			if (!OriginalColors.TryGetValue(image, out var value))
			{
				OriginalColors.Add(image, value = image.color);
			}
			image.color = (__state ? Color.Lerp(value, ChargeReadyTint, 0.62f) : value);
		}
	}
}
