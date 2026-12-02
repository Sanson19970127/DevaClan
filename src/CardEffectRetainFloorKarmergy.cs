using System.Collections;

namespace DevaClan;

public sealed class CardEffectRetainFloorKarmergy : DevaEffectBase
{
	public override IEnumerator ApplyEffect(CardEffectState e, CardEffectParams p, ICoreGameManagers g, ISystemManagers sys)
	{
		RoomState roomState = DevaEffectBase.Room(p, g);
		if (roomState != null)
		{
			BattleMemory.Active.RetainKarmergyFloors.Add(roomState.GetRoomIndex());
		}
		yield break;
	}
}
