using System;

using System.Collections.Generic;

using System.IO;

using System.Linq;

using BepInEx;

using BepInEx.Logging;

using Conductor.Extensions;

using Conductor.UI;

using HarmonyLib;

using Microsoft.Extensions.Configuration;

using SimpleInjector;

using TrainworksReloaded.Base.Extensions;

using TrainworksReloaded.Core;

using TrainworksReloaded.Core.Extensions;

using TrainworksReloaded.Core.Interfaces;



namespace DevaClan;



[BepInPlugin("sanson.DevaClan", "Deva Clan / 天人氏族", "0.5.1")]

[BepInDependency("TrainworksReloaded.Plugin", BepInDependency.DependencyFlags.HardDependency)]

[BepInDependency("Conductor", BepInDependency.DependencyFlags.HardDependency)]

public sealed class Plugin : BaseUnityPlugin

{

	public const string Guid = "sanson.DevaClan";



	internal static ManualLogSource Log;



	internal static ChargeResource Charge;



	internal static ConstructSummonResource ConstructSummons;



	internal static CardStatistics.TrackedValueType ConstructSummonStat;



	internal static CardStatistics.TrackedValueType ChargeStat;



	internal static readonly Dictionary<string, CardData> Cards = new Dictionary<string, CardData>();



	internal static readonly Dictionary<string, CharacterData> Units = new Dictionary<string, CharacterData>();



	internal static readonly Dictionary<string, CardUpgradeData> Upgrades = new Dictionary<string, CardUpgradeData>();



	internal static readonly Dictionary<string, RelicData> Relics = new Dictionary<string, RelicData>();



	internal static readonly Dictionary<string, CharacterTriggerData> Triggers = new Dictionary<string, CharacterTriggerData>();



	internal static SubtypeData Construct;



	internal static string KarmaId;



	internal static string EssenceRetentionId;



	internal static CharacterTriggerData.Trigger ResetTrigger;



	public void Awake()

	{

		Log = base.Logger;

		string root = Path.GetDirectoryName(base.Info.Location);

		string[] files = (from p in Directory.GetFiles(Path.Combine(root, "json"), "*.json", SearchOption.AllDirectories)

			select p.Substring(root.Length + 1).Replace('\\', '/')).OrderBy((string p) => p, StringComparer.Ordinal).ToArray();

		if (files.Length == 0)

		{

			throw new InvalidOperationException("DevaClan content JSON is missing; install the complete package.");

		}

		if (files.Length > 1 && files.Any((string p) => string.Equals(p, "json/content.json", StringComparison.OrdinalIgnoreCase)))

		{

			throw new InvalidOperationException("Old json/content.json and modular JSON coexist. Back up and replace the complete DevaClan folder, or run Install.cmd.");

		}

		Railhead.GetBuilder().Configure("sanson.DevaClan", delegate(IConfigurationBuilder c)

		{

			c.AddMergedJsonFile(files.ToList());

		});

		Railend.ConfigurePostAction(delegate(Container c)

		{

			IRegister<CardData> instance = c.GetInstance<IRegister<CardData>>();

			string[] cards = ContentIds.Cards;

			foreach (string text in cards)

			{

				Cards[text] = instance.GetValueOrDefault("sanson.DevaClan".GetId("Card", text));

			}

			IRegister<CharacterData> instance2 = c.GetInstance<IRegister<CharacterData>>();

			cards = ContentIds.Units;

			foreach (string text2 in cards)

			{

				Units[text2] = instance2.GetValueOrDefault("sanson.DevaClan".GetId("Character", text2));

			}

			IRegister<CardUpgradeData> instance3 = c.GetInstance<IRegister<CardUpgradeData>>();

			cards = ContentIds.Upgrades;

			foreach (string text3 in cards)

			{

				Upgrades[text3] = instance3.GetValueOrDefault("sanson.DevaClan".GetId("Upgrade", text3));

			}

			IRegister<RelicData> instance4 = c.GetInstance<IRegister<RelicData>>();

			cards = ContentIds.Relics;

			foreach (string text4 in cards)

			{

				Relics[text4] = instance4.GetValueOrDefault("sanson.DevaClan".GetId("RelicData", text4));

			}

			IRegister<CharacterTriggerData> instance5 = c.GetInstance<IRegister<CharacterTriggerData>>();

			cards = ContentIds.Triggers;

			foreach (string text5 in cards)

			{

				Triggers[text5] = instance5.GetValueOrDefault("sanson.DevaClan".GetId("CTrigger", text5));

			}

			Construct = c.GetInstance<IRegister<SubtypeData>>().GetValueOrDefault("sanson.DevaClan".GetId("Subtype", "Construct"));

			KarmaId = c.GetInstance<IRegister<StatusEffectData>>().GetValueOrDefault("sanson.DevaClan".GetId("StatusEffect", "karmergy")).GetStatusId();

			EssenceRetentionId = c.GetInstance<IRegister<StatusEffectData>>().GetValueOrDefault("sanson.DevaClan".GetId("StatusEffect", "essenceRetention"))?.GetStatusId();

			ChargeStat = c.GetInstance<IRegister<CardStatistics.TrackedValueType>>().GetValueOrDefault("sanson.DevaClan".GetId("TrackedValueTypeEnum", "Charge"), CardStatistics.TrackedValueType.SubtypeInDeck);

			ResetTrigger = c.GetInstance<IRegister<CharacterTriggerData.Trigger>>().GetValueOrDefault("sanson.DevaClan".GetId("CTriggerEnum", "OnReset"), CharacterTriggerData.Trigger.OnDeath);

			BattleMusicPool.Bind(c.GetInstance<IRegister<UnityEngine.AudioClip>>(), root);

			ConstructSummonStat = c.GetInstance<IRegister<CardStatistics.TrackedValueType>>().GetValueOrDefault("sanson.DevaClan".GetId("TrackedValueTypeEnum", "ConstructSummons"), CardStatistics.TrackedValueType.SubtypeInDeck);

			ConstructSummons = new ConstructSummonResource();

			ConstructSummonStat.SetTrackedValueHandler(ConstructSummons);

			Charge = new ChargeResource();

			ChargeStat.SetTrackedValueHandler(Charge);

			HudManager.GetHUD("sanson.DevaClan", "ChargeHud")?.SetTrackedValueHandler(Charge);

			int num = Cards.Count((KeyValuePair<string, CardData> k) => k.Value == null) + Units.Count((KeyValuePair<string, CharacterData> k) => k.Value == null) + Upgrades.Count((KeyValuePair<string, CardUpgradeData> k) => k.Value == null) + Relics.Count((KeyValuePair<string, RelicData> k) => k.Value == null) + Triggers.Count((KeyValuePair<string, CharacterTriggerData> k) => k.Value == null);

			Log.LogInfo($"DEVA VALIDATION: {Cards.Count} cards, {Units.Count} units, {Relics.Count} relics; missing registrations={num}.");

			if (num != 0)

			{

				Log.LogError("Deva content registration incomplete.");

			}

			Log.LogInfo($"DEVA LOCALIZATION: initialized translation storage for {LocalizationCompatibility.RepairedTerms} terms.");

		});

		new Harmony("sanson.DevaClan").PatchAll();

		Log.LogInfo("Deva Clan 0.5.1 loaded; Trainworks 0.8.2 / Conductor 0.6.1, Divine War essences + 0.5.1 fixes.");

	}



	internal static bool Has(ICoreGameManagers g, string id)

	{

		if (g != null && Relics.TryGetValue(id, out var data) && data != null)

		{

			return g.GetSaveManager().GetAllRelics().Any((RelicState r) => r.GetRelicDataID() == data.GetID());

		}

		return false;

	}



	internal static bool Is(CharacterState c, string id)

	{

		if (c != null && Units.TryGetValue(id, out var value))

		{

			return c.GetSourceCharacterData() == value;

		}

		return false;

	}



	internal static bool Is(CardState c, string id)

	{

		if (c != null && Cards.TryGetValue(id, out var value))

		{

			return c.GetCardDataID() == value.GetID();

		}

		return false;

	}



	internal static bool IsConstruct(CharacterState c)

	{

		if (c != null && Construct != null)

		{

			return c.GetHasSubtype(Construct);

		}

		return false;

	}



	internal static bool IsConstruct(CardState c)

	{

		if (c == null)

		{

			return false;

		}

		return c.GetSpawnCharacterData()?.GetSubtypes()?.Contains(Construct) == true;

	}



	internal static int Level(CharacterState c, string path)

	{

		if (c == null)

		{

			return 0;

		}

		CardState spawnerCard = c.GetSpawnerCard();

		for (int num = 3; num > 0; num--)

		{

			if (Upgrades.TryGetValue(path + num, out var value) && ((spawnerCard != null && spawnerCard.HasUpgrade(value)) || c.HasUpgrade(value)))

			{

				return num;

			}

		}

		return 0;

	}



	internal static List<CharacterState> Floor(RoomState room, Team.Type team = Team.Type.Monsters)

	{

		List<CharacterState> list = new List<CharacterState>();

		if (room != null)

		{

			room.AddCharactersToList(list, team);

		}

		return list.Where((CharacterState c) => c != null && c.IsAlive && !c.IsDestroyed).ToList();

	}



	internal static void Gain(ICoreGameManagers g, int n, CardState card = null)

	{

		if (Charge == null)

		{

			return;

		}

		g.GetCardStatistics().IncrementStat(card, ChargeStat, n);

		if (!g.GetSaveManager().PreviewMode && !SaveManager.IsInUndoModeStatic)

		{

			// Only refresh ability availability. Refreshing the room attachment

			// display on every Charge change caused repeated UI refreshes while

			// selecting/placing units.

			g.GetMonsterManager().RefreshCharacterAbilityUI();

		}

	}

}

