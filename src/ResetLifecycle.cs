using System.Collections.Generic;

namespace DevaClan;

internal static class ResetLifecycle
{
	private static readonly Dictionary<CharacterState, ResetContext> contexts = new Dictionary<CharacterState, ResetContext>();

	internal static bool IsResetReplacementActive { get; private set; }

	internal static void Begin(ResetContext context)
	{
		contexts.Add(context.Original, context);
	}

	internal static void End(CharacterState unit)
	{
		contexts.Remove(unit);
		IsResetReplacementActive = false;
	}

	internal static ResetContext Get(CharacterState unit)
	{
		if (!(unit != null) || !contexts.TryGetValue(unit, out var value))
		{
			return null;
		}
		return value;
	}

	internal static void BeginReplacement()
	{
		IsResetReplacementActive = true;
	}
}
