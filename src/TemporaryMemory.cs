namespace DevaClan;

internal static class TemporaryMemory
{
	internal static bool Contains(CharacterState unit)
	{
		if (unit == null)
		{
			return false;
		}
		Memory active = BattleMemory.Active;
		CardState spawnerCard = unit.GetSpawnerCard();
		if (!active.TemporaryUnits.Contains(unit) && (spawnerCard == null || !active.TemporaryCards.Contains(spawnerCard)))
		{
			if (!unit.IsDestroyed)
			{
				return unit.GetStatusEffectStacks(Effects.TemporaryId) > 0;
			}
			return false;
		}
		return true;
	}

	internal static void Remember(CharacterState unit, bool force = false)
	{
		if (!(unit == null) && (force || Contains(unit)))
		{
			BattleMemory.Active.TemporaryUnits.Add(unit);
			CardState spawnerCard = unit.GetSpawnerCard();
			if (spawnerCard != null)
			{
				BattleMemory.Active.TemporaryCards.Add(spawnerCard);
			}
		}
	}

	internal static void Mark(CharacterState unit)
	{
		if (!(unit == null) && !unit.IsDestroyed)
		{
			Remember(unit, force: true);
			if (unit.GetStatusEffectStacks(Effects.TemporaryId) == 0)
			{
				unit.AddStatusEffect(Effects.TemporaryId, 1, (CharacterState)null, allowModification: false);
			}
		}
	}

	internal static void Restore(CharacterState unit)
	{
		if (Contains(unit))
		{
			Mark(unit);
		}
	}

	internal static void Copy(CardState source, CardState copy)
	{
		if (source != null && copy != null && BattleMemory.Active.TemporaryCards.Contains(source))
		{
			BattleMemory.Active.TemporaryCards.Add(copy);
		}
	}
}
