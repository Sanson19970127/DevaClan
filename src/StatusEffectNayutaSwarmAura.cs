namespace DevaClan;

// Persistent room enchantment for Nayuta's swarm path. The status is
// non-stackable, so resetting or re-entering a construct cannot add the same
// attack bonus more than once.
public sealed class StatusEffectNayutaSwarmAura : StatusEffectState
{
	private int AttackBonus()
	{
		return GetParamInt();
	}

	public override void OnStacksAdded(CharacterState c, int n, CharacterState.AddStatusEffectParams p, ICoreGameManagers g)
	{
		c.BuffDamage(n * AttackBonus(), null, fromStatusEffect: true);
	}

	public override void OnStacksRemoved(CharacterState c, int n, ICoreGameManagers g)
	{
		c.DebuffDamage(n * AttackBonus(), null, fromStatusEffect: true);
	}

	public override int GetEffectMagnitude(int stacks = 1)
	{
		return stacks * AttackBonus();
	}
}
