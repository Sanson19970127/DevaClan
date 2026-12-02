using Conductor.TrackedValues;
using Conductor.UI;

namespace DevaClan;

public sealed class ChargeHud : ClassMechanicHud
{
	public override void Refresh(SaveManager saveManager, PlayerManager playerManager, CardManager cardManager)
	{
		if (Plugin.Charge != null)
		{
			ShowCount(Plugin.Charge.GetCurrentValue());
		}
	}

	protected override void HandleValueChanged(TrackedValueChangedParams changedParams)
	{
		if (changedParams.entryDuration == CardStatistics.EntryDuration.ThisTurn)
		{
			if (SaveManager.IsInUndoModeStatic)
			{
				ShowCount(changedParams.value);
			}
			else
			{
				base.HandleValueChanged(changedParams);
			}
		}
	}
}
