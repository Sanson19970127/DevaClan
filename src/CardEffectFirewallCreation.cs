using System.Collections;
using System.Collections.Generic;

namespace DevaClan;

public sealed class CardEffectFirewallCreation : DevaEffectBase
{
	public override bool TestEffect(CardEffectState e, CardEffectParams p, ICoreGameManagers g)
	{
		return DevaEffectBase.CanSpawn(p, g);
	}

	public override IEnumerator ApplyEffect(CardEffectState e, CardEffectParams p, ICoreGameManagers g, ISystemManagers sys)
	{
		yield return Effects.Spawn("Firewall", DevaEffectBase.Room(p, g), p, g, temporary: true);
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
