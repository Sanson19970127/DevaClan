using System;

namespace DevaClan;

internal static class ChampionStats
{
	internal static int Extra(CardState card)
	{
		bool flag = Plugin.Is(card, "Mara");
		bool flag2 = Plugin.Is(card, "Nayuta");
		if (!flag && !flag2)
		{
			return 0;
		}
		string[] obj = ((!flag) ? new string[3] { "NayutaServer", "NayutaSwarm", "NayutaRecreate" } : new string[3] { "MaraCreator", "MaraLiberation", "MaraAsura" });
		int num = 0;
		int num2 = 0;
		string[] array = obj;
		foreach (string text in array)
		{
			for (int num3 = 3; num3 > 0; num3--)
			{
				if (Plugin.Upgrades.TryGetValue(text + num3, out var value) && card.HasUpgrade(value))
				{
					num += num3;
					num2 += (flag ? (20 * (num3 - 1)) : (new int[3] { 0, 5, 15 })[num3 - 1]);
					break;
				}
			}
		}
		if (num == 0)
		{
			return 0;
		}
		return (flag ? (20 * (Math.Min(3, num) - 1)) : (new int[3] { 0, 5, 15 })[Math.Min(3, num) - 1]) - num2;
	}
}
