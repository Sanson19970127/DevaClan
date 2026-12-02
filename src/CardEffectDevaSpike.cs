using System.Collections;

namespace DevaClan;

public sealed class CardEffectDevaSpike : DevaEffectBase
{
	public override IEnumerator ApplyEffect(CardEffectState e, CardEffectParams p, ICoreGameManagers g, ISystemManagers sys)
	{
		int lastPlayedCost = p.playedCard.GetLastPlayedCost();
		StatusEffectStackData[] stacks = e.GetParamStatusEffectStackDataModified(g.GetRelicManager(), null, p.playedCard);
		int perStack = (stacks != null && stacks.Length > 0) ? stacks[0].count : 2;
		foreach (CharacterState item in DevaEffectBase.Targets(p))
		{
			AddStatus(item, Plugin.KarmaId, perStack * lastPlayedCost, e, p);
		}
		Plugin.Gain(g, lastPlayedCost, p.playedCard);
		yield break;
	}
}
