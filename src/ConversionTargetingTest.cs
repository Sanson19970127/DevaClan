using HarmonyLib;

namespace DevaClan;

[HarmonyPatch(typeof(GameEffectHelper), "TestEffect")]
internal static class ConversionTargetingTest
{
	private static void Prefix(CardEffectState effectState, CardEffectParams cardEffectParams, ref bool previewMode)
	{
		if (ConversionTargetingScope.Depth > 0 && Plugin.Is(cardEffectParams.playedCard, "Convert") && effectState.GetCardEffect() is CardEffectGainEnergy)
		{
			previewMode = false;
		}
	}
}
