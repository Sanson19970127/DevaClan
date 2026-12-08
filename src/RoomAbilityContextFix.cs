using HarmonyLib;

namespace DevaClan;

// Room abilities are activated without a normal card-drop target. Ensure the
// room that owns the ability is used as the selected room, so Conductor's
// native Evoke can see the room snapshot and fire on its characters.
[HarmonyPatch(typeof(CardManager), "PlayAnyCard")]
internal static class RoomAbilityContextFix
{
	private static void Prefix(CardState cardState, RoomState roomThatActivatedAbility, ref int roomIndexOverride)
	{
		if (cardState != null && roomThatActivatedAbility != null && cardState.IsRoomAbility())
		{
			roomIndexOverride = roomThatActivatedAbility.GetRoomIndex();
		}
	}
}
