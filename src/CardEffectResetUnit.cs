using System.Collections;
using System.Linq;

namespace DevaClan;

public class CardEffectResetUnit : DevaTargetEffect
{
	public override IEnumerator ApplyEffect(CardEffectState e, CardEffectParams p, ICoreGameManagers g, ISystemManagers sys)
	{
		foreach (CharacterState item in from t in DevaEffectBase.Targets(p)
			where TestEffectOnTarget(e, p, t, g)
			select t)
		{
			yield return Effects.Reset(item, p, g);
		}
	}
}
