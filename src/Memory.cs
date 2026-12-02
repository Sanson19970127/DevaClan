using System.Collections.Generic;

namespace DevaClan;

internal sealed class Memory
{
	public Dictionary<CardState, int> Karma = new Dictionary<CardState, int>();

	public Dictionary<CardState, int> Discounts = new Dictionary<CardState, int>();

	public HashSet<CardState> Dead = new HashSet<CardState>();

	public int AbilitiesThisTurn;

    public int PendingRecyclerCharge;

	public bool PrayerWheelDrawnThisTurn;

	public Dictionary<CharacterState, int> GuardHits = new Dictionary<CharacterState, int>();

	public HashSet<int> RetainKarmergyFloors = new HashSet<int>();

	public HashSet<int> Relentless = new HashSet<int>();

	public Dictionary<CardState, CardState> GiantOwners = new Dictionary<CardState, CardState>();

	public HashSet<CharacterState> Stasis = new HashSet<CharacterState>();

	public Dictionary<CharacterState, int> TurnSilence = new Dictionary<CharacterState, int>();

	public HashSet<CardState> TemporaryCards = new HashSet<CardState>();

	public HashSet<CharacterState> TemporaryUnits = new HashSet<CharacterState>();

	public Memory Clone()
	{
		return new Memory
		{
			Karma = new Dictionary<CardState, int>(Karma),
			Discounts = new Dictionary<CardState, int>(Discounts),
			Dead = new HashSet<CardState>(Dead),
			AbilitiesThisTurn = AbilitiesThisTurn,
            PendingRecyclerCharge = PendingRecyclerCharge,
			PrayerWheelDrawnThisTurn = PrayerWheelDrawnThisTurn,
			GuardHits = new Dictionary<CharacterState, int>(GuardHits),
			RetainKarmergyFloors = new HashSet<int>(RetainKarmergyFloors),
			Relentless = new HashSet<int>(Relentless),
			GiantOwners = new Dictionary<CardState, CardState>(GiantOwners),
			Stasis = new HashSet<CharacterState>(Stasis),
			TurnSilence = new Dictionary<CharacterState, int>(TurnSilence),
			TemporaryCards = new HashSet<CardState>(TemporaryCards),
			TemporaryUnits = new HashSet<CharacterState>(TemporaryUnits)
		};
	}
}
