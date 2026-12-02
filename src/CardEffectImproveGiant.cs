using System.Collections;
using System.Linq;

namespace DevaClan;

public sealed class CardEffectImproveGiant : DevaTargetEffect
{
	public override bool TestEffectOnTarget(CardEffectState e, CardEffectParams p, CharacterState target, ICoreGameManagers g)
	{
		if (DevaEffectBase.Alive(target))
		{
			return Plugin.Is(target, "Giant");
		}
		return false;
	}

	public override IEnumerator ApplyEffect(CardEffectState e, CardEffectParams p, ICoreGameManagers g, ISystemManagers sys)
	{
		int level = e.GetParamInt();
		foreach (CharacterState item in from t in DevaEffectBase.Targets(p)
			where Plugin.Is(t, "Giant")
			select t)
		{
			CardState spawnerCard = item.GetSpawnerCard();
			CardState owner = null;
			if (spawnerCard != null)
			{
				BattleMemory.Active.GiantOwners.TryGetValue(spawnerCard, out owner);
			}
			owner = owner ?? DevaEffectBase.Actor(p)?.GetSpawnerCard();
			CharacterState replacement = null;
			yield return Effects.Reset(item, p, g, delegate(CharacterState c)
			{
				replacement = c;
			});
			if (!(replacement == null) && replacement.IsAlive && !replacement.IsDestroyed)
			{
				int attack = level;
				int health = 1;
				yield return Effects.Grow(replacement, attack, health, g, permanent: true);
				if (owner != null && !g.GetSaveManager().PreviewMode)
				{
					CardUpgradeState cardUpgradeState = new CardUpgradeState();
					cardUpgradeState.Setup(Plugin.Upgrades["GiantGrowth" + level]);
					owner.GetCardStateModifiers().AddUpgrade(cardUpgradeState);
				}
			}
		}
	}
}
