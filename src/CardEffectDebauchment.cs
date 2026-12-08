using System.Collections;

namespace DevaClan;

public sealed class CardEffectDebauchment : DevaEffectBase
{
	public override IEnumerator ApplyEffect(CardEffectState e, CardEffectParams p, ICoreGameManagers g, ISystemManagers sys)
	{
		StatusEffectStackData[] stacks = e.GetParamStatusEffectStackDataModified(g.GetRelicManager(), null, p.playedCard);
		int amount = (stacks != null && stacks.Length > 0 && stacks[0].count > 0) ? stacks[0].count : 4;
		foreach (CharacterState target in DevaEffectBase.Targets(p))
		{
			target.SetHealth(1, target.GetMaxHP());
			AddStatus(target, DevaEffectBase.StatusId(e, Plugin.KarmaId), amount, e, p);
		}
		yield break;
	}
}
