using Conductor.TrackedValues;

namespace DevaClan;

public sealed class ConstructSummonResource : SimpleGlobalTrackedValueHandler
{
	public override void UpdateStatsForNextTurn()
	{
	}

	public override void UpdateStatsForFirstTurn()
	{
		Reset();
	}
}
