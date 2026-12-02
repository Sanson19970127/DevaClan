using System.Collections.Generic;
using System.Linq;

namespace DevaClan;

public abstract class DevaEffectBase : CardEffectBase
{
	public override PropDescriptions CreateEditorInspectorDescriptions()
	{
		return new PropDescriptions();
	}

	protected static bool Alive(CharacterState c)
	{
		if (c != null && c.IsAlive)
		{
			return !c.IsDestroyed;
		}
		return false;
	}

	protected static CharacterState Actor(CardEffectParams p)
	{
		return p.characterThatActivatedAbility ?? p.selfTarget;
	}

	protected static IEnumerable<CharacterState> Targets(CardEffectParams p)
	{
		return p.targets.Where(Alive).ToArray();
	}

	protected static RoomState Room(CardEffectParams p, ICoreGameManagers g)
	{
		return Actor(p)?.GetCurrentRoom() ?? p.GetSelectedRoom(g.GetRoomManager());
	}

	protected static bool CanSpawn(CardEffectParams p, ICoreGameManagers g)
	{
		RoomState roomState = Room(p, g);
		if (roomState != null && !roomState.GetIsPyreRoom())
		{
			return roomState.GetRemainingSpawnPointCount(Team.Type.Monsters) > 0;
		}
		return false;
	}

	protected static int StatusCount(CardEffectState e, int fallback, int index = 0)
	{
		StatusEffectStackData[] paramStatusEffectStackData = e.GetParamStatusEffectStackData();
		if (paramStatusEffectStackData == null || paramStatusEffectStackData.Length <= index)
		{
			return fallback;
		}
		return paramStatusEffectStackData[index].count;
	}

	protected static string StatusId(CardEffectState e, string fallback, int index = 0)
	{
		StatusEffectStackData[] paramStatusEffectStackData = e.GetParamStatusEffectStackData();
		if (paramStatusEffectStackData == null || paramStatusEffectStackData.Length <= index || string.IsNullOrEmpty(paramStatusEffectStackData[index].statusId))
		{
			return fallback;
		}
		return paramStatusEffectStackData[index].statusId;
	}

	protected void AddStatus(CharacterState target, string id, int count, CardEffectState e, CardEffectParams p)
	{
		if (Alive(target) && count != 0)
		{
			CharacterState.AddStatusEffectParams addStatusEffectParams = new CharacterState.AddStatusEffectParams
			{
				sourceCardState = p.playedCard,
				sourceRelicState = p.sourceRelic,
				sourceIsHero = (e.GetSourceTeamType() == Team.Type.Heroes),
				fromEffectType = GetType()
			};
			target.AddStatusEffect(id, count, addStatusEffectParams, Actor(p), allowModification: true, p.isFromHiddenTrigger);
		}
	}

	public override bool TestEffectOnTarget(CardEffectState e, CardEffectParams p, CharacterState target, ICoreGameManagers g)
	{
		return Alive(target);
	}

	public override void GetTooltipsStatusList(CardEffectState e, ref List<string> ids)
	{
		StatusEffectStackData[] paramStatusEffectStackData = e.GetParamStatusEffectStackData();
		if (paramStatusEffectStackData == null)
		{
			return;
		}
		StatusEffectStackData[] array = paramStatusEffectStackData;
		foreach (StatusEffectStackData statusEffectStackData in array)
		{
			if (!string.IsNullOrEmpty(statusEffectStackData.statusId) && !ids.Contains(statusEffectStackData.statusId))
			{
				ids.Add(statusEffectStackData.statusId);
			}
		}
	}
}
