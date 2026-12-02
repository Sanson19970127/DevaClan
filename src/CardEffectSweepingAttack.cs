using System.Collections;
namespace DevaClan;
public sealed class CardEffectSweepingAttack : DevaEffectBase
{
    public override IEnumerator ApplyEffect(CardEffectState e, CardEffectParams p, ICoreGameManagers g, ISystemManagers sys)
    {
        var actor = Actor(p);
        if (!Alive(actor)) yield break;
        bool added = !actor.HasStatusEffect("sweep");
        if (added) actor.AddStatusEffect("sweep", 1, actor, allowModification: false);
        try { yield return Effects.Attack(actor, g); }
        finally
        {
            if (added && actor != null && !actor.IsDestroyed)
                actor.RemoveStatusEffect("sweep", 1, allowModification: false);
        }
    }
}
