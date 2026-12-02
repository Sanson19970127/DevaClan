using System.Collections;
using System.Linq;

namespace DevaClan;

public sealed class CardEffectSilkPull : DevaTargetEffect
{
	public override bool TestEffectOnTarget(CardEffectState e, CardEffectParams p, CharacterState target, ICoreGameManagers g)
	{
		if (DevaEffectBase.Alive(target) && p.characterThatActivatedAbility != null && target != p.characterThatActivatedAbility && target.GetCurrentRoomIndex() != p.characterThatActivatedAbility.GetCurrentRoomIndex() && !target.IsOuterTrainBoss() && !target.HasStatusEffect("immobile"))
		{
			return (p.characterThatActivatedAbility.GetCurrentRoom()?.GetRemainingSpawnPointCount(target.GetTeamType()) ?? 0) > 0;
		}
		return false;
	}

	public override IEnumerator ApplyEffect(CardEffectState e, CardEffectParams p, ICoreGameManagers g, ISystemManagers sys)
	{
		CharacterState self = DevaEffectBase.Actor(p);
		foreach (CharacterState item in from t in DevaEffectBase.Targets(p)
			where TestEffectOnTarget(e, p, t, g)
			select t)
		{
			CardEffectParams cardEffectParams = new CardEffectParams
			{
				playedCard = p.playedCard,
				characterThatActivatedAbility = self
			};
			cardEffectParams.targets.Add(item);
			yield return CardEffectBump.Bump(null, cardEffectParams, g, self.GetCurrentRoomIndex() - item.GetCurrentRoomIndex());
		}
	}
}
