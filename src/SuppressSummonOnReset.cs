using HarmonyLib;

namespace DevaClan;

[HarmonyPatch(typeof(CombatManager), "QueueAndRunTrigger")]
internal static class SuppressSummonOnReset
{
	private static bool Prefix(CharacterState character, CharacterTriggerData.Trigger trigger)
	{
		if (trigger == CharacterTriggerData.Trigger.OnSpawn)
		{
			return !ResetLifecycle.IsResetReplacementActive;
		}
		return true;
	}
}
