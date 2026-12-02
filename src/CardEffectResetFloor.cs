using System.Collections;

namespace DevaClan;

public sealed class CardEffectResetFloor : DevaEffectBase
{
	public override IEnumerator ApplyEffect(CardEffectState e, CardEffectParams p, ICoreGameManagers g, ISystemManagers sys)
	{
		foreach (CharacterState item in Plugin.Floor(DevaEffectBase.Room(p, g)))
		{
			yield return Effects.Reset(item, p, g);
		}
	}
}
