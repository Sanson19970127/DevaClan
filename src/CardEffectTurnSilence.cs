using System;
using System.Collections;
using System.Linq;

namespace DevaClan;

public sealed class CardEffectTurnSilence : DevaEffectBase
{
	public override IEnumerator ApplyEffect(CardEffectState e, CardEffectParams p, ICoreGameManagers g, ISystemManagers sys)
	{
		foreach (CharacterState item in from t in DevaEffectBase.Targets(p)
			where t.GetTeamType() == Team.Type.Heroes
			select t)
		{
			int statusEffectStacks = item.GetStatusEffectStacks("silenced");
			StatusEffectStackData[] stacks = e.GetParamStatusEffectStackDataModified(g.GetRelicManager(), null, p.playedCard);
			int amount = (stacks != null && stacks.Length > 0) ? stacks[0].count : 1;
			AddStatus(item, DevaEffectBase.StatusId(e, "silenced"), amount, e, p);
			int num = Math.Max(0, item.GetStatusEffectStacks("silenced") - statusEffectStacks);
			if (num > 0)
			{
				BattleMemory.Active.TurnSilence[item] = (BattleMemory.Active.TurnSilence.TryGetValue(item, out var value) ? (value + num) : num);
			}
		}
		yield break;
	}
}
