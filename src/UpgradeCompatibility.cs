using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;

namespace DevaClan;

internal static class Mindfulness
{
    internal static int Count(CardState card)
    {
        if (card == null || !Plugin.Upgrades.TryGetValue("MindfulnessStoneUpgrade", out var data) || data == null) return 0;
        return card.GetCardStateModifiers().GetCardUpgrades().Concat(card.GetTemporaryCardStateModifiers().GetCardUpgrades()).Count(u => u.GetCardUpgradeDataId() == data.GetID());
    }

    internal static int Count(CharacterState unit)
    {
        if (!Plugin.Upgrades.TryGetValue("MindfulnessStoneUpgrade", out var data) || data == null) return 0;
        return Math.Max(Count(unit.GetSpawnerCard()), unit.GetAppliedUpgradeCount(data));
    }

    internal static bool Eligible(ICardDataAccessible card)
    {
        if (card == null || card.GetCardType() != CardType.Monster) return false;
        CardData ability;
        int count = 0;
        if (card is CardState state)
        {
            var character = state.GetSpawnCharacterData();
            if (character == null) return false;
            ability = CharacterState.GetInitialUnitAbility(character, state, out _);
            count = Count(state);
        }
        else ability = card.GetSpawnCharacterData()?.GetUnitAbilityCardData();
        return ability != null && ability.GetCooldownAfterActivated() - count >= 2;
    }
}

[HarmonyPatch(typeof(CharacterState), "GetUnitAbilityCooldown")]
internal static class MindfulnessCooldown
{
    private static void Postfix(CharacterState __instance, ref int __result)
    { if (__result > 0) __result = Math.Max(1, __result - Mindfulness.Count(__instance)); }
}

[HarmonyPatch(typeof(CharacterState), "GetUnitAbilityCooldownAtSpawn")]
internal static class MindfulnessSpawnCooldown
{
    private static void Postfix(CharacterState __instance, ref int __result)
    { if (__result > 0) __result = Math.Max(1, __result - Mindfulness.Count(__instance)); }
}

// Native effects read the effective cooldown before writing it back. Convert
// that value to the stored baseline, so repeated changes/copies do not discount twice.
[HarmonyPatch(typeof(CharacterState), "SetUnitAbilityCooldown")]
internal static class MindfulnessSetCooldown
{
    private static void Prefix(CharacterState __instance, ref int cooldown)
    { cooldown = Math.Max(1, cooldown) + Mindfulness.Count(__instance); }
}

[HarmonyPatch(typeof(CharacterState), "AddUnitAbilityInternal")]
internal static class MindfulnessAddedAbility
{
    private static void Prefix(CharacterState __instance, ref int cooldownToSet)
    { if (cooldownToSet > 0) cooldownToSet = Math.Max(1, cooldownToSet - Mindfulness.Count(__instance)); }
}

// Non-generic guard. The 0.3.2 crash came from injecting the generic
// CardUpgradeMaskData.FilterCard; this exact method is the final application
// check and can safely reject only the mindfulness stone.
[HarmonyPatch(typeof(CardUpgradeHelper), "CanApplyUpgradeToCard")]
internal static class MindfulnessUpgradeGuard
{
    private static bool Prefix(CardState cardToUpgrade, CardUpgradeState upgradeState, ref bool __result)
    {
        if (cardToUpgrade == null || upgradeState == null) return true;
        if (!Plugin.Upgrades.TryGetValue("MindfulnessStoneUpgrade", out var data) || data == null) return true;
        if (upgradeState.GetCardUpgradeDataId() != data.GetID()) return true;
        if (Mindfulness.Eligible(cardToUpgrade)) return true;
        __result = false;
        return false;
    }
}

// DeckScreen.FilterCards builds the visual candidate list for upgrades. Tagging
// ineligible cards here makes them grey out in the list, instead of relying on
// the generic CardUpgradeMaskData.FilterCard patch that crashed 0.3.2.
[HarmonyPatch(typeof(DeckScreen), "FilterCards")]
internal static class MindfulnessCardListFilter
{
    private static void Postfix(List<CardState> sourceCards, List<CardUpgradeMaskData> filters, bool leaveFilteredCards)
    {
        if (sourceCards == null || filters == null) return;
        if (!Plugin.Upgrades.TryGetValue("MindfulnessStoneUpgrade", out var data) || data == null) return;
        var mindFilters = data.GetFilters();
        if (mindFilters == null) return;
        var mindNames = new HashSet<string>(mindFilters.Where(f => f != null).Select(f => f.GetName()));
        bool applies = filters.Any(f => f != null && mindNames.Contains(f.GetName()));
        if (!applies) return;
        for (int i = sourceCards.Count - 1; i >= 0; i--)
        {
            var c = sourceCards[i];
            if (c == null || Mindfulness.Eligible(c)) continue;
            if (leaveFilteredCards) c.CurrentDisabledReason = CardState.UpgradeDisabledReason.NotEligible;
            else sourceCards.RemoveAt(i);
        }
    }
}
