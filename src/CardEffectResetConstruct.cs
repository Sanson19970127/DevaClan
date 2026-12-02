namespace DevaClan;

public sealed class CardEffectResetConstruct : CardEffectResetUnit
{
	public override bool TestEffectOnTarget(CardEffectState e, CardEffectParams p, CharacterState target, ICoreGameManagers g)
	{
		if (DevaEffectBase.Alive(target) && target.GetTeamType() == Team.Type.Monsters)
		{
			return Plugin.IsConstruct(target);
		}
		return false;
	}
}
