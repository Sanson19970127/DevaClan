using System.Collections;

namespace DevaClan;

public sealed class CardEffectIdatenRecall : DevaEffectBase
{
	public override bool CanPlayWhenHandFull => false;

	public override IEnumerator ApplyEffect(CardEffectState e, CardEffectParams p, ICoreGameManagers g, ISystemManagers sys)
	{
		CharacterState self = DevaEffectBase.Actor(p);
		yield return Effects.Attack(self, g);
		if (g.GetSaveManager().PreviewMode || !DevaEffectBase.Alive(self) || self.HasStatusEffect("cardless"))
		{
			yield break;
		}
		CardManager cm = g.GetCardManager();
		CardState card = self.GetSpawnerCard();
		if (card != null && cm.GetBelowHandSize() && !cm.IsCardInStandByPile(card) && !cm.GetHand().Contains(card) && card.HasTrait<CardTraitEphemeral>() && cm.GetPurgedPile().Contains(card))
		{
			cm.GetPurgedPile().RemoveAll((CardState c) => c == card);
			cm.MoveToStandByPile(card, wasPlayed: false, wasExhausted: false, new RemoveFromStandByCondition(() => cm.CheckMonsterRemoveFromStandByCondition(self)), null, HandUI.DiscardEffect.None, wasRestoredExhaustedOrEaten: true);
		}
		if (card != null && cm.IsCardInStandByPile(card) && !cm.GetHand().Contains(card))
		{
			yield return cm.ReturnUnitCardToHand(self, keepTemporaryUpgrades: true, overflowToDrawPile: false, returnEquipmentToHand: false);
		}
	}
}
