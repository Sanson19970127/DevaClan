using System;
using HarmonyLib;
using I2.Loc;
using TrainworksReloaded.Base.Localization;

namespace DevaClan;

[HarmonyPatch(typeof(CustomLocalizationTermRegistry), "SetLanguage")]
internal static class LocalizationCompatibility
{
	internal static int RepairedTerms;

	internal static bool IsDevaTerm(string key)
	{
		if (string.IsNullOrEmpty(key))
		{
			return false;
		}
		if (key.StartsWith("Default/", StringComparison.Ordinal) || key.StartsWith("Default\\", StringComparison.Ordinal))
		{
			key = key.Substring(8);
		}
		int num = key.IndexOf("sanson.DevaClan", StringComparison.Ordinal);
		if (num < 0 || (num > 0 && key[num - 1] != '-'))
		{
			return false;
		}
		int num2 = num + "sanson.DevaClan".Length;
		if (num2 < key.Length)
		{
			if (key[num2] != '-')
			{
				return key[num2] == '_';
			}
			return true;
		}
		return false;
	}

	internal static void Prefix(TermData termData)
	{
		if (termData != null && IsDevaTerm(termData.Term))
		{
			LanguageSourceData languageSourceData = termData.languageSourceData;
			if (languageSourceData != null && termData.Languages.Length < languageSourceData.mLanguages.Count)
			{
				termData.Group = termData.Group;
				termData.SetNumLanguages(languageSourceData.mLanguages.Count);
				RepairedTerms++;
			}
		}
	}
}
