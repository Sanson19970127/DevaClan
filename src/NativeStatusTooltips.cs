using System;
using HarmonyLib;

namespace DevaClan;

[HarmonyPatch(typeof(StatusEffectManager), "GetLocalizedCardTooltipTextKey")]
internal static class NativeStatusTooltips
{
	internal static string Resolve(string statusId, string cardKey, Func<string, bool> hasTranslation)
	{
		if (statusId != "relentless" && statusId != "untouchable")
		{
			return cardKey;
		}
		if (hasTranslation(cardKey))
		{
			return cardKey;
		}
		string localizedCharacterTooltipTextKey = StatusEffectManager.GetLocalizedCharacterTooltipTextKey(statusId);
		if (!hasTranslation(localizedCharacterTooltipTextKey))
		{
			return cardKey;
		}
		return localizedCharacterTooltipTextKey;
	}

	private static void Postfix(string statusId, ref string __result)
	{
		__result = Resolve(statusId, __result, (string key) => key.HasTranslation());
	}
}
