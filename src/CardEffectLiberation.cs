using System.Collections;

namespace DevaClan;

public sealed class CardEffectLiberation : DevaTargetEffect
{
	public override IEnumerator ApplyEffect(CardEffectState e, CardEffectParams p, ICoreGameManagers g, ISystemManagers sys)
	{
		foreach (CharacterState item in DevaEffectBase.Targets(p))
		{
			int damage = item.GetAttackDamage();
			RoomState floor = item.GetCurrentRoom();
			yield return item.Sacrifice(p.playedCard);
			foreach (CharacterState item2 in Plugin.Floor(floor, Team.Type.Heroes))
			{
				yield return Effects.Damage(item2, damage, p, g);
			}
		}
	}
}
