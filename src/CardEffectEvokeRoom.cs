using System.Collections;
using Conductor.Triggers;

namespace DevaClan;

// Room abilities are native cards triggered by TrainRoomAttachmentState. The
// abandoned 0.3.2 build patched CardManager.PlayAnyCard to recover the source
// room; this explicit effect keeps the same behavior without that patch.
public sealed class CardEffectEvokeRoom : DevaEffectBase
{
	public override IEnumerator ApplyEffect(CardEffectState e, CardEffectParams p, ICoreGameManagers g, ISystemManagers sys)
	{
		RoomState room = p.roomThatActivatedAbility ?? Actor(p)?.GetCurrentRoom() ?? p.GetSelectedRoom(g.GetRoomManager());
		if (room == null)
		{
			yield break;
		}
		foreach (CharacterState c in Plugin.Floor(room))
		{
			if (c != null && c.IsAlive && !c.IsDestroyed)
			{
				yield return g.GetCombatManager().QueueAndRunTrigger(c, CharacterTriggers.Evoke);
			}
		}
	}
}
