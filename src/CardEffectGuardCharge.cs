using System.Collections;

namespace DevaClan;

// Native on_hit trigger implementation for Guard Construct. Counting in the
// effect avoids patching CharacterState.DoOnHitStatusEffects, which was one of
// the riskier parts of the abandoned 0.3.2 build.
public sealed class CardEffectGuardCharge : DevaEffectBase
{
	public override IEnumerator ApplyEffect(CardEffectState e, CardEffectParams p, ICoreGameManagers g, ISystemManagers sys)
	{
		CharacterState c = p.cardTriggeredCharacter ?? p.selfTarget ?? p.characterThatActivatedAbility ?? ((p.targets != null && p.targets.Count > 0) ? p.targets[0] : null);
		if (!Alive(c) || c.GetTeamType() != Team.Type.Monsters || c.HasStatusEffect("silenced"))
		{
			yield break;
		}
		Memory memory = BattleMemory.Active;
		memory.GuardHits.TryGetValue(c, out int hits);
		hits++;
		if (hits >= 2)
		{
			hits = 0;
			Plugin.Gain(g, 1);
		}
		memory.GuardHits[c] = hits;
	}
}
