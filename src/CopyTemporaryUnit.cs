using HarmonyLib;

namespace DevaClan;

[HarmonyPatch(typeof(CharacterHelper), "CopyCharacterStats")]
internal static class CopyTemporaryUnit
{
	private static void Postfix(CharacterState copyToChar, CharacterState copyFromChar)
	{
		if (TemporaryMemory.Contains(copyFromChar))
		{
			TemporaryMemory.Mark(copyToChar);
		}
	}
}
