using System.Collections;

namespace DevaClan;

public sealed class CardEffectPreserveResetStatuses : DevaEffectBase
{
	public override IEnumerator ApplyEffect(CardEffectState e, CardEffectParams p, ICoreGameManagers g, ISystemManagers sys)
	{
		ResetLifecycle.Get(p.selfTarget)?.PreserveEquipment(g.GetSaveManager());
		yield break;
	}
}
