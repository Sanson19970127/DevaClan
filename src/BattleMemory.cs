namespace DevaClan;

internal static class BattleMemory
{
	private static Memory actual = new Memory();

	private static Memory preview = new Memory();

	private static bool isPreview;

	internal static Memory Active
	{
		get
		{
			if (!isPreview)
			{
				return actual;
			}
			return preview;
		}
	}

	internal static void Clear()
	{
		actual = new Memory();
		preview = new Memory();
		isPreview = false;
	}

	internal static void BeginPreview()
	{
		preview = actual.Clone();
		isPreview = true;
	}

	internal static void EndPreview()
	{
		preview = actual.Clone();
		isPreview = false;
	}

	internal static void Remember(CharacterState unit)
	{
		TemporaryMemory.Remember(unit);
		CardState cardState = unit?.GetSpawnerCard();
		if (cardState != null && Plugin.KarmaId != null)
		{
			Active.Karma[cardState] = unit.GetStatusEffectStacks(Plugin.KarmaId);
		}
	}
}
