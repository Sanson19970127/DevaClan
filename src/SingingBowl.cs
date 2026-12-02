using System.Collections;

namespace DevaClan;

internal static class SingingBowl
{
	internal static IEnumerator AfterAbility(CardState ability, CharacterState user, bool hasRelic)
	{
		if (hasRelic && ability != null && ability.IsUnitAbility() && !(user == null) && user.GetTeamType() == Team.Type.Monsters && !user.IsDestroyed && user.IsAlive)
		{
			CardUpgradeState cardUpgradeState = new CardUpgradeState();
			cardUpgradeState.Setup();
			cardUpgradeState.SetSerializeScalingValues(value: true);
			cardUpgradeState.SetAttackDamage(3);
			cardUpgradeState.SetAdditionalHP(3);
			yield return user.ApplyCardUpgrade(cardUpgradeState);
		}
	}
}
