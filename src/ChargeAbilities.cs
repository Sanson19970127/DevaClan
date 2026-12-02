using System.Linq;

namespace DevaClan;

internal static class ChargeAbilities
{
	internal static bool Affordable(int cooldown, int charge)
	{
		if (cooldown > 0)
		{
			return charge >= cooldown;
		}
		return false;
	}

	internal static bool CanPay(int cooldown, ICoreGameManagers g)
	{
		if (g != null && Plugin.Charge != null)
		{
			return Affordable(cooldown, Plugin.Charge.GetCurrentValue(g.GetSaveManager().PreviewMode));
		}
		return false;
	}

	internal static bool CanPayCurrent(int cooldown)
	{
		if (Plugin.Charge != null)
		{
			return Affordable(cooldown, Plugin.Charge.GetCurrentValue());
		}
		return false;
	}

	internal static TrainRoomAttachmentState FindRoomAbility(RoomState room, CardState ability, bool preview)
	{
		if (room == null || ability == null)
		{
			return null;
		}
		return (preview ? room.PreviewAttachments : room.Attachments).FirstOrDefault((TrainRoomAttachmentState a) => a.IsActive && a.TrainSide == Team.Type.Monsters && a.UpgradeStates.Any<(CardUpgradeState, CardUpgradeData)>(((CardUpgradeState, CardUpgradeData) u) => u.Item2.GetRoomAbilityUpgrade()?.GetID() == ability.GetCardDataID()));
	}
}
