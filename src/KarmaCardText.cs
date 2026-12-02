using HarmonyLib;

namespace DevaClan;

// Show the retained Karmergy count on a unit card while it is in hand.
// BattleMemory.Active.Karma is the same store SpawnMemory uses to restore the
// status when the card is played again.
[HarmonyPatch(typeof(CardState), "GenerateCardBodyText")]
internal static class KarmaCardText
{
	private static void Postfix(CardState __instance, ref string generatedText)
	{
		if (__instance == null || !__instance.IsMonsterCard())
		{
			return;
		}
		if (!BattleMemory.Active.Karma.TryGetValue(__instance, out int count) || count <= 0)
		{
			return;
		}
		string line = string.Format("sanson.DevaClan_KarmaOnCard".Localize(), count);
		generatedText = string.IsNullOrEmpty(generatedText) ? line : generatedText + "\n" + line;
	}
}
