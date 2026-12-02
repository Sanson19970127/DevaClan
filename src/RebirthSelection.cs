using System;
using System.Linq;

namespace DevaClan;

internal sealed class RebirthSelection
{
	private readonly CardManager cards;

	internal bool Completed { get; private set; }

	internal CardState Selected { get; private set; }

	internal bool HasCandidates => cards.GetExhaustedPile().Any((CardState c) => IsCandidate(c, cards));

	internal RebirthSelection(CardManager cards)
	{
		this.cards = cards;
	}

	internal static bool IsCandidate(CardState card, CardManager cards)
	{
		if (card != null && card.GetCardType() == CardType.Monster && BattleMemory.Active.Dead.Contains(card))
		{
			return cards.GetExhaustedPile().Contains(card);
		}
		return false;
	}

	internal DeckScreen.Params CreateParams(string titleKey)
	{
		return new DeckScreen.Params
		{
			mode = DeckScreen.Mode.CardEffectSelection,
			targetMode = TargetMode.Exhaust,
			cardTypeFilter = CardType.Monster,
			allowSelectChampion = true,
			showCancel = true,
			excludeFilteredOutCards = true,
			ignoreDefaultFilters = true,
			titleKey = titleKey,
			instructionsKey = "ScreenDeck_Select_CardEffectRecursion",
			filterFunc = (CardState c) => !IsCandidate(c, cards)
		};
	}

	internal void Choose(CardState card)
	{
		if (!Completed)
		{
			Selected = (IsCandidate(card, cards) ? card : null);
			Completed = true;
		}
	}

	internal void Cancel()
	{
		if (!Completed)
		{
			Selected = null;
			Completed = true;
		}
	}

	internal void Bind(DeckScreen deck, Action close)
	{
		deck.AddDeckScreenCardStateChosenDelegate(delegate(CardState c)
		{
			Choose(c);
			close();
		});
		deck.AddDeckScreenCancelCallback(Cancel);
	}
}
