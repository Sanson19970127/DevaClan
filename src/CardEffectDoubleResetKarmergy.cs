using System.Collections;

namespace DevaClan;

public sealed class CardEffectDoubleResetKarmergy : DevaEffectBase
{
	public override IEnumerator ApplyEffect(CardEffectState e, CardEffectParams p, ICoreGameManagers g, ISystemManagers sys)
	{
		ResetContext resetContext = ResetLifecycle.Get(p.selfTarget);
		if (resetContext != null)
		{
			resetContext.Karma *= 2;
		}
		yield break;
	}
}
