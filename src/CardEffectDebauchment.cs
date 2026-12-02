using System.Collections;

namespace DevaClan;

public sealed class CardEffectDebauchment : DevaEffectBase
{
	public override IEnumerator ApplyEffect(CardEffectState e, CardEffectParams p, ICoreGameManagers g, ISystemManagers sys)
	{
		foreach (CharacterState target in DevaEffectBase.Targets(p))
		{
			target.SetHealth(1, target.GetMaxHP());
			AddStatus(target, DevaEffectBase.StatusId(e, Plugin.KarmaId), DevaEffectBase.StatusCount(e, 4), e, p);
		}
		yield break;
	}
}
