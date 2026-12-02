using System.Collections;
using System.Linq;

namespace DevaClan;

public sealed class CardEffectFormatConstruct : DevaTargetEffect
{
	public override bool TestEffectOnTarget(CardEffectState e, CardEffectParams p, CharacterState target, ICoreGameManagers g)
	{
		if (DevaEffectBase.Alive(target) && target.GetTeamType() == Team.Type.Monsters)
		{
			return Plugin.IsConstruct(target);
		}
		return false;
	}

	public override IEnumerator ApplyEffect(CardEffectState e, CardEffectParams p, ICoreGameManagers g, ISystemManagers sys)
	{
		foreach (CharacterState item in DevaEffectBase.Targets(p).Where(Plugin.IsConstruct))
		{
			yield return item.Sacrifice(p.playedCard);
			Plugin.Gain(g, e.GetParamInt(), p.playedCard);
			if (!g.GetSaveManager().PreviewMode)
			{
				g.GetCardManager().DrawCards(1, p.playedCard);
			}
		}
	}
}
