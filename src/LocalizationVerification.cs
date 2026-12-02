using HarmonyLib;
using I2.Loc;
using TrainworksReloaded.Base.Localization;

namespace DevaClan;

[HarmonyPatch(typeof(CustomLocalizationTermRegistry), "LoadData")]
internal static class LocalizationVerification
{
	private static void Postfix()
	{
		int num = 0;
		int num2 = 0;
		bool flag = false;
		bool flag2 = false;
		foreach (LanguageSourceData source in LocalizationManager.Sources)
		{
			int languageIndex = source.GetLanguageIndex("Chinese", AllowDiscartingRegion: true, SkipDisabled: false);
			if (languageIndex < 0)
			{
				continue;
			}
			foreach (TermData mTerm in source.mTerms)
			{
				if (LocalizationCompatibility.IsDevaTerm(mTerm.Term))
				{
					num++;
					string text = ((languageIndex < mTerm.Languages.Length) ? mTerm.Languages[languageIndex] : null);
					if (string.IsNullOrEmpty(text))
					{
						num2++;
					}
					if (mTerm.Term == "CardData_nameKey-sanson.DevaClan-Card-Mara")
					{
						flag = true;
						flag2 = text == "“魔罗”波旬";
						Plugin.Log.LogInfo("DEVA LOCALIZATION CHECK: language=" + source.mLanguages[languageIndex].Name + "; Mara=" + text + "; expected=“魔罗”波旬.");
					}
				}
			}
		}
		string data = string.Format("DEVA LOCALIZATION CHECK: repaired={0}; terms={1}; missing Chinese={2}; Mara={3}.", LocalizationCompatibility.RepairedTerms, num, num2, (flag && flag2) ? "PASS" : "FAIL");
		if (num == 0 || num2 != 0 || !flag || !flag2)
		{
			Plugin.Log.LogError(data);
		}
		else
		{
			Plugin.Log.LogInfo(data);
		}
	}
}
