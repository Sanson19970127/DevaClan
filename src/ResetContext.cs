using System.Collections.Generic;
using System.Linq;

namespace DevaClan;

internal sealed class ResetContext
{
	internal readonly CharacterState Original;

	internal int Karma;

	internal CardState Equipment;

	internal KeyValuePair<string, int>[] PositiveStatuses = new KeyValuePair<string, int>[0];

	internal ResetContext(CharacterState original, int karma)
	{
		Original = original;
		Karma = karma;
	}

	internal void PreserveEquipment(SaveManager saveManager)
	{
		Equipment = Original.GetEquipment().FirstOrDefault((CardState e) => IsSoulBackup(e, saveManager, new HashSet<int>()));
		if (Equipment != null)
		{
			List<CharacterState.StatusEffectStack> statusEffectStacks = new List<CharacterState.StatusEffectStack>();
			Original.GetStatusEffects(ref statusEffectStacks);
			PositiveStatuses = (from s in statusEffectStacks
				where s.Count > 0 && s.State.GetDisplayCategory() == StatusEffectData.DisplayCategory.Positive && s.State.GetStatusId() != Plugin.KarmaId
				select new KeyValuePair<string, int>(s.State.GetStatusId(), s.Count)).ToArray();
		}
	}

	private static bool IsSoulBackup(CardState card, SaveManager saveManager, HashSet<int> visited)
	{
		if (card == null)
		{
			return false;
		}
		if (Plugin.Is(card, "SoulBackup"))
		{
			return true;
		}
		CardStateModifiers modifiers = card.GetCardStateModifiers();
		if (modifiers == null)
		{
			return false;
		}
		if (modifiers.GraftedEquipmentCardState != null && IsSoulBackup(modifiers.GraftedEquipmentCardState, saveManager, visited))
		{
			return true;
		}
		foreach (CardUpgradeState upgrade in modifiers.GetCardUpgrades())
		{
			if (upgrade != null && Plugin.Upgrades.TryGetValue("SoulBackupUpgrade", out var soulUpgrade) && upgrade.GetCardUpgradeDataId() == soulUpgrade.GetID())
			{
				return true;
			}
		}
		foreach (CardEffectState effect in card.GetEffectStates())
		{
			CardUpgradeData effectUpgrade = effect?.GetParamCardUpgradeData();
			if (effectUpgrade != null && Plugin.Upgrades.TryGetValue("SoulBackupUpgrade", out var soulUpgrade2) && effectUpgrade.GetID() == soulUpgrade2.GetID())
			{
				return true;
			}
		}
		if (saveManager != null)
		{
			foreach (int mergedId in modifiers.GetMergedCardStateIDs())
			{
				if (!visited.Add(mergedId))
				{
					continue;
				}
				CardState merged = saveManager.GetMergedCardState(mergedId);
				if (IsSoulBackup(merged, saveManager, visited))
				{
					return true;
				}
			}
		}
		return false;
	}
}
