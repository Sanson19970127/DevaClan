using System.Collections;

namespace DevaClan;

public sealed class CardEffectConvertKarmergy : DevaTargetEffect
{
	public override IEnumerator ApplyEffect(CardEffectState e, CardEffectParams p, ICoreGameManagers g, ISystemManagers sys)
	{
		foreach (CharacterState item in DevaEffectBase.Targets(p))
		{
			int statusEffectStacks = item.GetStatusEffectStacks(Plugin.KarmaId);
			item.RemoveStatusEffect(Plugin.KarmaId, statusEffectStacks, allowModification: false);
			yield return Effects.Grow(item, statusEffectStacks * e.GetParamInt(), statusEffectStacks * e.GetParamInt(), g, permanent: true);
		}
	}
}
