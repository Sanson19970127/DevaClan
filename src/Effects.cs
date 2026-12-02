using System;
using System.Collections;
using System.Collections.Generic;

namespace DevaClan;

internal static class Effects
{
	internal static string TemporaryId => "sanson.DevaClan".ToLowerInvariant() + "_temporary";

	internal static void CreateConstruct(ICoreGameManagers g, bool ephemeral)
	{
		if (!g.GetSaveManager().PreviewMode)
		{
			string[] randomConstructs = ephemeral ? ContentIds.BlueprintConstructs : ContentIds.RandomConstructs;
			CardData cardData = Plugin.Cards[randomConstructs[RandomManager.Range(0, randomConstructs.Length, RngId.Battle)]];
			CardManager.AddCardUpgradingInfo addCardUpgradingInfo = new CardManager.AddCardUpgradingInfo
			{
				tempCardUpgrade = true
			};
			if (ephemeral)
			{
				addCardUpgradingInfo.upgradeDatas.Add(Plugin.Upgrades["EphemeralUpgrade"]);
			}
			else
			{
				addCardUpgradingInfo.upgradeDatas.Add(Plugin.Upgrades["CreationCostReduction"]);
			}
			g.GetCardManager().AddNewCardWithSpecialPlacement(cardData, CardPile.HandPile, ephemeral, permanent: false, 0, 1, addCardUpgradingInfo);
		}
	}

	internal static IEnumerator Attack(CharacterState c, ICoreGameManagers g, CharacterState enemy = null)
	{
		if (!(c == null) && c.IsAlive && !c.IsDestroyed && (!(enemy != null) || (enemy.IsAlive && !enemy.IsDestroyed)))
		{
			yield return g.GetCombatManager().RunUnitTurn(c, g.GetMonsterManager(), g.GetHeroManager(), c.GetCurrentRoomIndex(), allowTheft: false, (enemy == null) ? null : new List<CharacterState> { enemy }, ignoreAttackPrevention: true);
			if (!g.GetSaveManager().PreviewMode && c != null && !c.IsDestroyed)
			{
				TargetHelper.AttackInfo attackInfo = new TargetHelper.AttackInfo();
				c.GetCurrentRoom()?.AddCharactersToList(attackInfo.othersInRoom, Team.Type.Heroes | Team.Type.Monsters);
				yield return g.GetCombatManager().DoForegroundMoveAnimations(attackInfo);
			}
		}
	}

	internal static IEnumerator Damage(CharacterState c, int n, CardEffectParams p, ICoreGameManagers g)
	{
		if (!(c == null) && c.IsAlive && !c.IsDestroyed)
		{
			yield return g.GetCombatManager().ApplyDamageToTarget(n, c, new CombatManager.ApplyDamageToTargetParameters
			{
				playedCard = p.playedCard,
				selfTarget = p.selfTarget,
				finalEffectInSequence = true
			});
		}
	}

	internal static IEnumerator Grow(CharacterState c, int attack, int health, ICoreGameManagers g, bool permanent)
	{
		CardUpgradeState up = new CardUpgradeState();
		up.Setup(Plugin.Upgrades["StatGrowth"]);
		up.SetSerializeScalingValues(value: true);
		up.SetAttackDamage(attack);
		up.SetAdditionalHP(health);
		yield return c.ApplyCardUpgrade(up);
		CardState spawnerCard = c.GetSpawnerCard();
		if (permanent && spawnerCard != null && !g.GetSaveManager().PreviewMode)
		{
			spawnerCard.GetCardStateModifiers().AddUpgrade(up);
		}
	}

	internal static void Standby(CardState card, CharacterState c, ICoreGameManagers g)
	{
		if (card != null && !c.HasStatusEffect("cardless") && !g.GetSaveManager().PreviewMode)
		{
			CardManager cm = g.GetCardManager();
			cm.RestoreExhaustedOrEatenCard(card);
			RemoveFromStandByCondition condition = new RemoveFromStandByCondition(() => cm.CheckMonsterRemoveFromStandByCondition(c));
			if (cm.IsCardInStandByPile(card))
			{
				cm.ChangeStandbyCondition(card, condition);
			}
			else
			{
				cm.MoveToStandByPile(card, wasPlayed: false, wasExhausted: false, condition);
			}
		}
	}

	internal static IEnumerator Reset(CharacterState c, CardEffectParams p, ICoreGameManagers g, Action<CharacterState> done = null)
	{
		if (c == null || !c.IsAlive || c.IsDestroyed || c.GetTeamType() != Team.Type.Monsters)
		{
			yield break;
		}
		TemporaryMemory.Remember(c);
		bool temporary = TemporaryMemory.Contains(c);
		RoomState room = c.GetCurrentRoom();
		int index = c.GetSpawnPoint().GetIndexInRoom();
		CharacterData data = c.GetSourceCharacterData();
		CardState card = c.GetSpawnerCard();
		int karma = c.GetStatusEffectStacks(Plugin.KarmaId);
		ResetContext reset = new ResetContext(c, karma);
		ResetLifecycle.Begin(reset);
		try
		{
			// Also detect fused/grafted equipment directly; the Soul Backup trigger
			// may not survive every equipment-merge representation.
			reset.PreserveEquipment(g.GetSaveManager());
			yield return g.GetCombatManager().QueueAndRunTrigger(c, Plugin.ResetTrigger);
			karma = reset.Karma;
			bool construct = Plugin.IsConstruct(c);
			CardState backup = reset.Equipment;
			KeyValuePair<string, int>[] saved = reset.PositiveStatuses;
			c.RemoveStatusEffect("undying", -1, allowModification: false);
			yield return c.Sacrifice(p.playedCard);
			if (card != null)
			{
				BattleMemory.Active.Karma[card] = karma;
			}
			CharacterState replacement = null;
			ResetLifecycle.BeginReplacement();
			yield return g.GetMonsterManager().CreateMonsterState(data, card, room.GetRoomIndex(), delegate(CharacterState n)
			{
				replacement = n;
			}, SpawnMode.SelectedSlot, room.GetMonsterPoint(Math.Min(index, g.GetSaveManager().GetNumSpawnPointsPerFloor(Team.Type.Monsters) - 1)));
			if (replacement == null)
			{
				yield break;
			}
			if (temporary)
			{
				TemporaryMemory.Mark(replacement);
			}
			Standby(card, replacement, g);
			if (card == null && karma > 0)
			{
				replacement.AddStatusEffect(Plugin.KarmaId, karma, (CharacterState)null, allowModification: false);
			}
			if (backup != null)
			{
				yield return replacement.AddEquipment(backup, g, grafted: false);
				if (!g.GetSaveManager().PreviewMode)
				{
					CardManager cardManager = g.GetCardManager();
					cardManager.RestoreExhaustedOrEatenCard(backup);
					RemoveFromStandByCondition condition = new RemoveFromStandByCondition(() => (!replacement.IsAlive || replacement.IsDestroyed || !replacement.GetEquipment().Contains(backup)) ? CardPile.DiscardPile : CardPile.KeepInStandBy);
					if (cardManager.IsCardInStandByPile(backup))
					{
						cardManager.ChangeStandbyCondition(backup, condition);
					}
					else
					{
						cardManager.MoveToStandByPile(backup, wasPlayed: false, wasExhausted: false, condition);
					}
				}
				KeyValuePair<string, int>[] array = saved;
				for (int num = 0; num < array.Length; num++)
				{
					KeyValuePair<string, int> keyValuePair = array[num];
					int num2 = keyValuePair.Value - replacement.GetStatusEffectStacks(keyValuePair.Key);
					if (num2 > 0)
					{
						replacement.AddStatusEffect(keyValuePair.Key, num2, (CharacterState)null, allowModification: false);
					}
				}
			}
			if (construct && Plugin.Has(g, "PrajnaShield"))
			{
				replacement.AddStatusEffect("damage shield", 1);
			}
			done?.Invoke(replacement);
			if (!g.GetSaveManager().PreviewMode)
			{
				ResetVisuals.Show(replacement);
			}
			yield return BalanceRules.AfterReset(replacement, g);
		}
		finally
		{
			ResetLifecycle.End(c);
		}
	}

	internal static IEnumerator Spawn(string id, RoomState room, CardEffectParams p, ICoreGameManagers g, bool temporary, CharacterState owner = null)
	{
		if (room == null || room.GetRemainingSpawnPointCount(Team.Type.Monsters) <= 0)
		{
			yield break;
		}
		CardState card = new CardState();
		card.Setup(Plugin.Cards[id], g.GetSaveManager());
		if (id == "Giant" && owner != null)
		{
			CardState spawnerCard = owner.GetSpawnerCard();
			foreach (CardUpgradeState item in spawnerCard?.GetCardStateModifiers().GetCardUpgrades() ?? new List<CardUpgradeState>())
			{
				for (int i = 1; i <= 3; i++)
				{
					if (item.GetCardUpgradeDataId() == Plugin.Upgrades["GiantGrowth" + i].GetID())
					{
						CardUpgradeState cardUpgradeState = new CardUpgradeState();
						cardUpgradeState.Setup(Plugin.Upgrades["StatGrowth"]);
						cardUpgradeState.SetSerializeScalingValues(value: true);
						cardUpgradeState.SetAttackDamage(i);
						cardUpgradeState.SetAdditionalHP(1);
						card.GetCardStateModifiers().AddUpgrade(cardUpgradeState);
					}
				}
			}
			BattleMemory.Active.GiantOwners[card] = spawnerCard;
		}
		CharacterState spawned = null;
		SpawnPoint spawnPoint = (((id.StartsWith("Perfect", StringComparison.Ordinal) || id == "Giant") && owner != null) ? owner.GetSpawnPoint() : null);
		yield return g.GetMonsterManager().CreateMonsterState(Plugin.Units[id], card, room.GetRoomIndex(), delegate(CharacterState c)
		{
			spawned = c;
		}, (spawnPoint != null) ? SpawnMode.SelectedSlot : SpawnMode.FrontSlot, spawnPoint, null, recruitedUnit: false, null, null, null, isCardless: false, delegate(CharacterState c)
		{
			if (temporary)
			{
				TemporaryMemory.Mark(c);
			}
		});
		if (spawned != null)
		{
			Standby(card, spawned, g);
		}
	}
}
