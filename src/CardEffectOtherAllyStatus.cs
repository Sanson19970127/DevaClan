using System.Linq;

namespace DevaClan;

public sealed class CardEffectOtherAllyStatus : CardEffectAddStatusEffect
{
	public override bool TestEffectOnTarget(CardEffectState e, CardEffectParams p, CharacterState target, ICoreGameManagers g)
	{
		if (target != null && target.IsAlive && !target.IsDestroyed && target.GetTeamType() == Team.Type.Monsters && p.characterThatActivatedAbility != null && target != p.characterThatActivatedAbility)
		{
			return target.GetCurrentRoomIndex() == p.characterThatActivatedAbility.GetCurrentRoomIndex();
		}
		return false;
	}

	public override bool TestEffect(CardEffectState e, CardEffectParams p, ICoreGameManagers g)
	{
		return p.targets.Any((CharacterState t) => TestEffectOnTarget(e, p, t, g));
	}
}
