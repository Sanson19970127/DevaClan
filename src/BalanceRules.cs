using System.Collections;
using System.Collections.Generic;

namespace DevaClan;

internal static class BalanceRules
{
	internal static int RetainedKarmergy(int stacks, bool friendly, int liberation, bool feast)
	{
		if (friendly)
		{
			if (!feast && liberation != 3)
			{
				if (liberation <= 0)
				{
					return 0;
				}
				return stacks / 2;
			}
			return stacks;
		}
		return 0;
	}

	internal static int ConstructAttackBonus(int summonCount)
	{
		return summonCount * 2;
	}

	internal static HashSet<int> ConsumeFeast()
	{
		HashSet<int> result = new HashSet<int>(BattleMemory.Active.RetainKarmergyFloors);
		BattleMemory.Active.RetainKarmergyFloors.Clear();
		return result;
	}

	internal static void AfterSummon(CharacterState unit, ICoreGameManagers g)
	{
		if (!(unit == null) && unit.GetTeamType() == Team.Type.Monsters && Plugin.IsConstruct(unit) && Plugin.ConstructSummons != null)
		{
			g.GetCardStatistics().IncrementStat(unit.GetSpawnerCard(), Plugin.ConstructSummonStat);
			if (unit.IsAlive && !unit.IsDestroyed && Plugin.Has(g, "BinaryPrayerBeads"))
			{
				unit.BuffDamage(ConstructAttackBonus(Plugin.ConstructSummons.GetCurrentValue(g.GetSaveManager().PreviewMode)));
			}
		}
	}

	internal static IEnumerator AfterReset(CharacterState replacement, ICoreGameManagers g)
	{
		if (replacement != null && replacement.IsAlive && !replacement.IsDestroyed && replacement.GetTeamType() == Team.Type.Monsters && Plugin.Has(g, "NirvanicWrath"))
		{
			yield return Effects.Attack(replacement, g);
		}
	}
}
