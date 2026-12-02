using System;
using HarmonyLib;

namespace DevaClan;

[HarmonyPatch(typeof(CommonSelectionBehavior), "PrunePossibleTargets")]
internal static class ConversionTargetingScope
{
	[ThreadStatic]
	internal static int Depth;

	private static void Prefix(CardState thisCard, out bool __state)
	{
		__state = Plugin.Is(thisCard, "Convert");
		if (__state)
		{
			Depth++;
		}
	}

	private static Exception Finalizer(Exception __exception, bool __state)
	{
		if (__state)
		{
			Depth--;
		}
		return __exception;
	}
}
