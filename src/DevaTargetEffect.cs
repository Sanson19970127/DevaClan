using System.Linq;

namespace DevaClan;

public abstract class DevaTargetEffect : DevaEffectBase
{
	public override bool TestEffect(CardEffectState e, CardEffectParams p, ICoreGameManagers g)
	{
		return p.targets.Any((CharacterState t) => TestEffectOnTarget(e, p, t, g));
	}
}
