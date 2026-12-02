using HarmonyLib;

namespace DevaClan;

[HarmonyPatch(typeof(CardManager), "CopyCardState")]
internal static class CopyTemporaryCard
{
	private static void Postfix(CardState sourceCardState, CardState __result)
	{
		TemporaryMemory.Copy(sourceCardState, __result);
	}
}
