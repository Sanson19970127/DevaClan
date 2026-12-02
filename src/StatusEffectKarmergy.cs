using System;

namespace DevaClan;

public sealed class StatusEffectKarmergy : StatusEffectState
{
	private int AttackPerStack(ICoreGameManagers g)
	{
		return 10 + (Plugin.Has(g, "KarmicIncense") ? 5 : 0);
	}

	public override void OnStacksAdded(CharacterState c, int n, CharacterState.AddStatusEffectParams p, ICoreGameManagers g)
	{
		c.BuffDamage(n * AttackPerStack(g), null, fromStatusEffect: true);
		c.SetHealth(c.GetHP() + n * 10, c.GetMaxHP() + n * 10);
	}

	public override void OnStacksRemoved(CharacterState c, int n, ICoreGameManagers g)
	{
		c.DebuffDamage(n * AttackPerStack(g), null, fromStatusEffect: true);
		int num = Math.Max(1, c.GetMaxHP() - n * 10);
		c.SetHealth(Math.Min(num, Math.Max(c.IsAlive ? 1 : 0, c.GetHP() - n * 10)), num);
	}

	public override int GetEffectMagnitude(int stacks = 1)
	{
		return stacks * 10;
	}
}
