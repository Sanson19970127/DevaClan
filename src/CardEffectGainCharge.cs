using System.Collections;

namespace DevaClan;

public sealed class CardEffectGainCharge : DevaEffectBase
{
	public override IEnumerator ApplyEffect(CardEffectState e, CardEffectParams p, ICoreGameManagers g, ISystemManagers sys)
	{
		Plugin.Gain(g, e.GetParamInt(), p.playedCard);
		yield break;
	}
}
