namespace DevaClan;

public sealed class CardEffectRitualReset : CardEffectResetUnit
{
	public override bool TestEffectOnTarget(CardEffectState e, CardEffectParams p, CharacterState target, ICoreGameManagers g)
	{
		if (DevaEffectBase.Alive(target) && target.GetTeamType() == Team.Type.Monsters)
		{
			return !Plugin.Is(target, "RitualTechnician");
		}
		return false;
	}
}
