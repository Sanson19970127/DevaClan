using System.Collections;
using System.Collections.Generic;

namespace DevaClan;

public sealed class CardEffectHologram : DevaTargetEffect
{
	public override bool TestEffect(CardEffectState e, CardEffectParams p, ICoreGameManagers g)
	{
		if (DevaEffectBase.CanSpawn(p, g))
		{
			return base.TestEffect(e, p, g);
		}
		return false;
	}

	public override IEnumerator ApplyEffect(CardEffectState e, CardEffectParams p, ICoreGameManagers g, ISystemManagers sys)
	{
		foreach (CharacterState item in DevaEffectBase.Targets(p))
		{
			CharacterState clone = null;
			yield return g.GetMonsterManager().CloneMonsterState(item, item.GetCurrentRoomIndex(), delegate(CharacterState c)
			{
				clone = c;
			}, g, SpawnMode.FrontSlot, null, null, recruitedUnit: false, null, null, null, isCardless: false, null, p.playedCard);
			if (DevaEffectBase.Alive(clone))
			{
				TemporaryMemory.Mark(clone);
			}
		}
	}

	public override void GetTooltipsStatusList(CardEffectState e, ref List<string> ids)
	{
		base.GetTooltipsStatusList(e, ref ids);
		if (!ids.Contains(Effects.TemporaryId))
		{
			ids.Add(Effects.TemporaryId);
		}
	}
}
