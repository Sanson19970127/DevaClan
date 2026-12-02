using System.Collections;

namespace DevaClan;

public sealed class CardEffectDirectedAttack : DevaTargetEffect
{
	public override bool TestEffectOnTarget(CardEffectState e, CardEffectParams p, CharacterState target, ICoreGameManagers g)
	{
		if (DevaEffectBase.Alive(target) && target.GetTeamType() == Team.Type.Heroes)
		{
			return target.GetCurrentRoomIndex() == p.characterThatActivatedAbility?.GetCurrentRoomIndex();
		}
		return false;
	}

	public override IEnumerator ApplyEffect(CardEffectState e, CardEffectParams p, ICoreGameManagers g, ISystemManagers sys)
	{
		foreach (CharacterState item in DevaEffectBase.Targets(p))
		{
			yield return Effects.Attack(DevaEffectBase.Actor(p), g, item);
		}
	}
}
