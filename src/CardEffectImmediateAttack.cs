using System.Collections;

namespace DevaClan;

public sealed class CardEffectImmediateAttack : DevaEffectBase
{
	public override IEnumerator ApplyEffect(CardEffectState e, CardEffectParams p, ICoreGameManagers g, ISystemManagers sys)
	{
		yield return Effects.Attack(DevaEffectBase.Actor(p), g);
	}
}
