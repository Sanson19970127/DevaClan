using System.Collections;
using System.Collections.Generic;

namespace DevaClan;

public sealed class CardEffectPerfectCreation : DevaEffectBase
{
	public override bool TestEffect(CardEffectState e, CardEffectParams p, ICoreGameManagers g)
	{
		return DevaEffectBase.CanSpawn(p, g);
	}

	public override IEnumerator ApplyEffect(CardEffectState e, CardEffectParams p, ICoreGameManagers g, ISystemManagers sys)
	{
		yield return Effects.Spawn("Perfect" + e.GetParamInt(), DevaEffectBase.Room(p, g), p, g, temporary: true, DevaEffectBase.Actor(p));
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
