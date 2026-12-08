using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;

namespace DevaClan;

[HarmonyPatch(typeof(CombatManager), "RunMonsterTurn")]
internal static class TurnStart
{
	private static IEnumerator Postfix(IEnumerator result, bool isFirstTurn, AllGameManagers ___allGameManagers)
	{
		ICoreGameManagers g = ___allGameManagers.GetCoreManagers();
        // Snapshot before temporary constructs die during this turn-start phase.
        // Those deaths belong to the following turn, not the current payout.
        int recycled = BattleMemory.Active.PendingRecyclerCharge;
        BattleMemory.Active.PendingRecyclerCharge = 0;
        if (recycled > 0) Plugin.Gain(g, recycled);
		BattleMemory.Active.AbilitiesThisTurn = 0;
		BattleMemory.Active.PrayerWheelDrawnThisTurn = false;
		HashSet<int> feastFloors = BalanceRules.ConsumeFeast();
		BattleMemory.Active.Karma.Clear();
		var hand = g.GetCardManager()?.GetHand();
		if (hand != null)
		{
			foreach (CardState handCard in hand)
			{
				handCard?.UpdateCardBodyText();
			}
		}
		BattleMemory.Active.Relentless.Clear();
		KeyValuePair<CharacterState, int>[] array = BattleMemory.Active.TurnSilence.ToArray();
		int i;
		for (i = 0; i < array.Length; i++)
		{
			KeyValuePair<CharacterState, int> keyValuePair = array[i];
			CharacterState key = keyValuePair.Key;
			if (key != null && !key.IsDestroyed && key.IsAlive)
			{
				int statusEffectStacks = key.GetStatusEffectStacks("silenced");
				if (statusEffectStacks > 0)
				{
					key.RemoveStatusEffect("silenced", Math.Min(statusEffectStacks, keyValuePair.Value), allowModification: false);
				}
			}
		}
		BattleMemory.Active.TurnSilence.Clear();
		foreach (CharacterState stasi in BattleMemory.Active.Stasis)
		{
			if (stasi != null && !stasi.IsDestroyed && stasi.IsAlive)
			{
				stasi.RemoveStatusEffect("untouchable", 1, allowModification: false);
			}
		}
		BattleMemory.Active.Stasis.Clear();
		for (int i2 = 0; i2 < g.GetRoomManager().GetNumRooms(); i2 = i)
		{
			List<CharacterState> list = Plugin.Floor(g.GetRoomManager().GetRoom(i2), Team.Type.Heroes | Team.Type.Monsters);
			int retain = (from c in list
				where c.GetTeamType() == Team.Type.Monsters && !c.HasStatusEffect("silenced")
				select Plugin.Level(c, "MaraLiberation")).DefaultIfEmpty(0).Max();
			foreach (CharacterState item in list)
			{
				int statusEffectStacks2 = item.GetStatusEffectStacks(Plugin.KarmaId);
				int num = BalanceRules.RetainedKarmergy(statusEffectStacks2, item.GetTeamType() == Team.Type.Monsters, retain, feastFloors.Contains(i2));
				if (item.GetTeamType() == Team.Type.Monsters && !string.IsNullOrEmpty(Plugin.EssenceRetentionId) && item.HasStatusEffect(Plugin.EssenceRetentionId))
				{
					num = statusEffectStacks2;
				}
				if (statusEffectStacks2 > num)
				{
					item.RemoveStatusEffect(Plugin.KarmaId, statusEffectStacks2 - num, allowModification: false);
				}
				if (TemporaryMemory.Contains(item))
				{
					yield return item.Sacrifice(null);
				}
			}
			i = i2 + 1;
		}
		if (isFirstTurn && Plugin.Has(g, "ReserveEnergy"))
		{
			Plugin.Gain(g, 5);
		}
		while (result.MoveNext())
		{
			yield return result.Current;
		}
	}
}
