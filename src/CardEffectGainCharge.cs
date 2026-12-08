using System.Collections;
using System.Collections.Generic;

namespace DevaClan;

public sealed class CardEffectGainCharge : DevaEffectBase
{
	public override IEnumerator ApplyEffect(CardEffectState e, CardEffectParams p, ICoreGameManagers g, ISystemManagers sys)
	{
		int amount = e.GetParamInt();
		StatusEffectStackData[] stacks = e.GetParamStatusEffectStackDataModified(g.GetRelicManager(), null, p.playedCard);
		if (stacks != null && stacks.Length > 0 && stacks[0].count > 0)
		{
			amount = stacks[0].count;
		}
		Plugin.Gain(g, amount, p.playedCard);
		yield break;
	}

	// The status entry is only a carrier for the base amount so Double Stack can
	// modify it; do not add a Karmergy tooltip to cards that only gain Charge.
	public override void GetTooltipsStatusList(CardEffectState e, ref List<string> ids)
	{
	}
}
