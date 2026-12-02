using System;
using System.Collections;

namespace DevaClan;

public sealed class CardEffectRebirth : DevaEffectBase
{
	public override bool CanPlayWhenHandFull => false;

	public override bool TestEffect(CardEffectState e, CardEffectParams p, ICoreGameManagers g)
	{
		return new RebirthSelection(g.GetCardManager()).HasCandidates;
	}

	public override IEnumerator ApplyEffect(CardEffectState e, CardEffectParams p, ICoreGameManagers g, ISystemManagers sys)
	{
		if (g.GetSaveManager().PreviewMode)
		{
			yield break;
		}
		RebirthSelection selection = new RebirthSelection(g.GetCardManager());
		if (!selection.HasCandidates)
		{
			yield break;
		}
		ScreenManager screens = sys.GetScreenManager();
		screens.SetScreenActive(ScreenName.Deck, active: true, delegate(IScreen screen)
		{
			if (!(screen is DeckScreen deckScreen))
			{
				selection.Cancel();
			}
			else
			{
				deckScreen.Setup(selection.CreateParams(p.playedCard.GetTitleKey()));
				selection.Bind(deckScreen, delegate
				{
					screens.SetScreenActive(ScreenName.Deck, active: false);
				});
			}
		});
		while (!selection.Completed)
		{
			yield return null;
		}
		CardState selected = selection.Selected;
		if (RebirthSelection.IsCandidate(selected, g.GetCardManager()))
		{
			CardUpgradeState cardUpgradeState = new CardUpgradeState();
			cardUpgradeState.Setup(Plugin.Upgrades["RebirthFree"]);
			cardUpgradeState.SetSerializeScalingValues(value: true);
			cardUpgradeState.SetCostReduction(Math.Max(0, selected.GetCostWithoutTraits()));
			selected.GetTemporaryCardStateModifiers().AddUpgrade(cardUpgradeState);
			BattleMemory.Active.Karma.TryGetValue(selected, out var value);
            var stacks = e.GetParamStatusEffectStackDataModified(g.GetRelicManager(), null, p.playedCard);
			BattleMemory.Active.Karma[selected] = value + (stacks.Length > 0 ? stacks[0].count : 5);
			g.GetCardManager().RestoreExhaustedOrEatenCard(selected);
			g.GetCardManager().DrawSpecificCard(selected, useEffectDelay: false, HandUI.DrawSource.Consume, p.playedCard);
		}
	}
}
