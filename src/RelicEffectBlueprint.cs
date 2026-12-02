using System.Collections;

namespace DevaClan;

public sealed class RelicEffectBlueprint : RelicEffectBase, ITurnPhaseStartOfPlayerTurnAfterDrawRelicEffect, ITurnPhaseTimingRelicEffect, IRelicEffect
{
	public override PropDescriptions CreateEditorInspectorDescriptions()
	{
		return new PropDescriptions();
	}

	public bool TestEffectTurnPhaseTiming(RelicEffectParams p, ICoreGameManagers g)
	{
		return true;
	}

	public IEnumerator ApplyEffectTurnPhaseTiming(RelicEffectParams p, ICoreGameManagers g)
	{
		Effects.CreateConstruct(g, ephemeral: true);
		yield break;
	}
}
