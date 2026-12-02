using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace DevaClan;

// A single effect applies both control statuses. Keeping them in one custom
// effect avoids any random selection between separate status entries.
public sealed class CardEffectSirenSong : DevaEffectBase
{
	public override IEnumerator ApplyEffect(CardEffectState e, CardEffectParams p, ICoreGameManagers g, ISystemManagers sys)
	{
		IEnumerable<CharacterState> targets = DevaEffectBase.Targets(p);
		if (!targets.Any())
		{
			RoomState room = DevaEffectBase.Room(p, g);
			if (room != null)
			{
				targets = Plugin.Floor(room, Team.Type.Heroes);
			}
		}
		foreach (CharacterState target in targets)
		{
			AddStatus(target, DevaEffectBase.StatusId(e, "dazed", 0), DevaEffectBase.StatusCount(e, 1, 0), e, p);
			AddStatus(target, DevaEffectBase.StatusId(e, "rooted", 1), DevaEffectBase.StatusCount(e, 1, 1), e, p);
		}
		yield break;
	}
}
