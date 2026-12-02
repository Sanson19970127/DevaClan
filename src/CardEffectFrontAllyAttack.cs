using System.Collections;
using System.Linq;

namespace DevaClan;

public sealed class CardEffectFrontAllyAttack : DevaEffectBase
{
	public override IEnumerator ApplyEffect(CardEffectState e, CardEffectParams p, ICoreGameManagers g, ISystemManagers sys)
	{
		yield return Effects.Attack(Plugin.Floor(DevaEffectBase.Room(p, g)).FirstOrDefault(), g);
	}
}
