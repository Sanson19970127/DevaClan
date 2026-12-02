using System.Collections;

namespace DevaClan;

public sealed class CardEffectFloorFocusAttack : DevaTargetEffect
{
	public override IEnumerator ApplyEffect(CardEffectState e, CardEffectParams p, ICoreGameManagers g, ISystemManagers sys)
	{
		foreach (CharacterState target in DevaEffectBase.Targets(p))
		{
			foreach (CharacterState item in Plugin.Floor(target.GetCurrentRoom()))
			{
				yield return Effects.Attack(item, g, target);
			}
		}
	}
}
