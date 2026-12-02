using System.Collections;

namespace DevaClan;

public sealed class CardEffectVajraGlare : DevaEffectBase
{
	public override IEnumerator ApplyEffect(CardEffectState e, CardEffectParams p, ICoreGameManagers g, ISystemManagers sys)
	{
		CharacterState self = DevaEffectBase.Actor(p);
		if (!DevaEffectBase.Alive(self))
		{
			yield break;
		}
		foreach (CharacterState item in Plugin.Floor(DevaEffectBase.Room(p, g), Team.Type.Heroes))
		{
			yield return Effects.Damage(item, self.GetAttackDamage(), p, g);
		}
	}
}
