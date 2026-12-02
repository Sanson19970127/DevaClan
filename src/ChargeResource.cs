using Conductor.TrackedValues;

namespace DevaClan;

public sealed class ChargeResource : SimpleGlobalTrackedValueHandler
{
	public override void UpdateStatsForNextTurn()
	{
	}

	public override void UpdateStatsForFirstTurn()
	{
		Reset();
	}

	public override void Reset()
	{
		base.Reset();
		BattleMemory.Clear();
	}

	public override void OnCombatPreviewEnabled()
	{
		base.OnCombatPreviewEnabled();
		BattleMemory.BeginPreview();
	}

	public override void OnCombatPreviewDisabled()
	{
		base.OnCombatPreviewDisabled();
		BattleMemory.EndPreview();
	}
}
