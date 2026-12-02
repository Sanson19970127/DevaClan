namespace DevaClan;

public sealed class StatusEffectTemporary : StatusEffectState
{
	public override void OnStacksAdded(CharacterState c, int n, CharacterState.AddStatusEffectParams p, ICoreGameManagers g)
	{
		if (n > 0)
		{
			TemporaryMemory.Remember(c, force: true);
		}
	}
}
