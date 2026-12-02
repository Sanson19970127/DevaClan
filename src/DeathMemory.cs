using HarmonyLib;

namespace DevaClan;

[HarmonyPatch(typeof(CardManager), "OnCharacterKilled")]
internal static class DeathMemory
{
	private static void Prefix(CharacterState killedUnit, ICoreGameManagers coreGameManagers)
	{
		if (killedUnit.GetTeamType() == Team.Type.Monsters)
		{
			BattleMemory.Remember(killedUnit);
			CardState spawnerCard = killedUnit.GetSpawnerCard();
			if (spawnerCard != null && !killedUnit.HasStatusEffect("cardless"))
			{
				BattleMemory.Active.Dead.Add(spawnerCard);
			}
			if (Plugin.IsConstruct(killedUnit) && Plugin.Has(coreGameManagers, "ChargeRecycler"))
			{
				BattleMemory.Active.PendingRecyclerCharge++;
			}
		}
	}
}
