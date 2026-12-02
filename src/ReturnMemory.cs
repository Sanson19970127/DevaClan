using HarmonyLib;

namespace DevaClan;

[HarmonyPatch(typeof(CardManager), "ReturnUnitCardToHand")]
internal static class ReturnMemory
{
	private static void Prefix(CharacterState character)
	{
		BattleMemory.Remember(character);
		character.GetSpawnerCard()?.UpdateCardBodyText();
	}
}
