using System.Collections;

namespace DevaClan;

public sealed class CardEffectTurnStasis : DevaEffectBase
{
	public override IEnumerator ApplyEffect(CardEffectState e, CardEffectParams p, ICoreGameManagers g, ISystemManagers sys)
	{
		foreach (CharacterState item in DevaEffectBase.Targets(p))
		{
			item.AddStatusEffect("untouchable", 1);
			BattleMemory.Active.Stasis.Add(item);
		}
		yield break;
	}
}
