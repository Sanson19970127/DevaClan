using System.Collections;
using HarmonyLib;

namespace DevaClan;

[HarmonyPatch(typeof(CardManager), "FireUnitTriggersForCardPlayed")]
[HarmonyAfter(new string[] { "Conductor" })]
internal static class AbilityEvents
{
	private static void Prefix(CardState playedCard, ref int playedRoomIndex, CharacterState characterThatActivatedAbility)
	{
		if (characterThatActivatedAbility != null && Plugin.Is(playedCard, "SilkPull") && characterThatActivatedAbility.GetTeamType() == Team.Type.Monsters)
		{
			playedRoomIndex = characterThatActivatedAbility.GetCurrentRoomIndex();
		}
	}

	private static IEnumerator Postfix(IEnumerator result, ICharacterManager characterManager, CardState playedCard, CharacterState characterThatActivatedAbility, int playedRoomIndex, AllGameManagers ___allGameManagers)
	{
		ICoreGameManagers g = ___allGameManagers.GetCoreManagers();
		while (result.MoveNext())
		{
			yield return result.Current;
		}
		if (!object.ReferenceEquals(characterManager, g.GetMonsterManager()))
		{
			yield break;
		}
		if (Plugin.Is(playedCard, "SixRealms"))
		{
			BattleMemory.Active.Discounts.Remove(playedCard);
		}
		if (!playedCard.IsAnyAbility() || (characterThatActivatedAbility != null && characterThatActivatedAbility.GetTeamType() != Team.Type.Monsters))
		{
			yield break;
		}
		Memory memory = BattleMemory.Active;
		foreach (CardState item in g.GetCardManager().GetHand())
		{
			if (Plugin.Is(item, "SixRealms"))
			{
				memory.Discounts.TryGetValue(item, out var value);
				memory.Discounts[item] = value + 1;
			}
		}
		g.GetCardManager().RefreshHandCards();
		if (characterThatActivatedAbility != null)
		{
			memory.AbilitiesThisTurn++;
			yield return SingingBowl.AfterAbility(playedCard, characterThatActivatedAbility, Plugin.Has(g, "SingingBowl"));
			if (Plugin.Has(g, "PrayerWheel") && memory.AbilitiesThisTurn >= 3 && !memory.PrayerWheelDrawnThisTurn)
			{
				memory.PrayerWheelDrawnThisTurn = true;
				g.GetCardManager().DrawCards(1);
			}
			if (Plugin.Has(g, "InsightCircuit") && RandomManager.Range(0, 4, g.GetSaveManager().PreviewMode ? RngId.BattleTest : RngId.Battle) == 0)
			{
				characterThatActivatedAbility.RemoveStatusEffect("cooldown", 999, allowModification: false);
			}
		}
	}
}
