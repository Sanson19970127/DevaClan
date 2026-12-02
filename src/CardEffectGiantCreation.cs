using System.Collections;

namespace DevaClan;

public sealed class CardEffectGiantCreation : DevaEffectBase
{
	public override bool TestEffect(CardEffectState e, CardEffectParams p, ICoreGameManagers g)
	{
		return DevaEffectBase.CanSpawn(p, g);
	}

	public override IEnumerator ApplyEffect(CardEffectState e, CardEffectParams p, ICoreGameManagers g, ISystemManagers sys)
	{
		yield return Effects.Spawn("Giant", DevaEffectBase.Room(p, g), p, g, temporary: false, DevaEffectBase.Actor(p));
	}
}
