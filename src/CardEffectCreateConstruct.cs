using System.Collections;

namespace DevaClan;

public sealed class CardEffectCreateConstruct : DevaEffectBase
{
	public override bool CanPlayWhenHandFull => false;

	public override IEnumerator ApplyEffect(CardEffectState e, CardEffectParams p, ICoreGameManagers g, ISystemManagers sys)
	{
		Effects.CreateConstruct(g, ephemeral: false);
		yield break;
	}
}
