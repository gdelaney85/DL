using System;
using System.Collections.Generic;
using SocialPoint.Base;
using SocialPoint.Hardware;
using SocialPoint.Locale;
using SocialPoint.Network;
using UnityEngine;

// Token: 0x02000BF7 RID: 3063
public class DLLocalizationManager : LocalizationManager
{
	// Token: 0x06005BD7 RID: 23511 RVA: 0x001A1A18 File Offset: 0x0019FC18
	public DLLocalizationManager(IHttpClient httpClient, IAppInfo appInfo) : base(httpClient, appInfo, null, LocalizationManager.CsvMode.NoCsv, null)
	{
		this.Loaded += this.FinishDownloadingCurrentLanguage;
		this.SupportedLanguages = new string[]
		{
			"en",
			"es",
			"de",
			"fr",
			"tr",
			"it",
			"pt",
			"br",
			"ja",
			"ko",
			"zh",
			"ru",
			"zh_Hant"
		};
		this.Localization.Debug = false;
	}

	// Token: 0x14000098 RID: 152
	// (add) Token: 0x06005BD8 RID: 23512 RVA: 0x001A1AE0 File Offset: 0x0019FCE0
	// (remove) Token: 0x06005BD9 RID: 23513 RVA: 0x001A1AFC File Offset: 0x0019FCFC
	public event DLLocalizationManager.LanguageFinishedChanging LanguageFinishedChangingEvent;

	// Token: 0x14000099 RID: 153
	// (add) Token: 0x06005BDA RID: 23514 RVA: 0x001A1B18 File Offset: 0x0019FD18
	// (remove) Token: 0x06005BDB RID: 23515 RVA: 0x001A1B34 File Offset: 0x0019FD34
	public event DLLocalizationManager.LanguageChanged LanguageChangedEvent;

	// Token: 0x17000B10 RID: 2832
	// (get) Token: 0x06005BDC RID: 23516 RVA: 0x001A1B50 File Offset: 0x0019FD50
	public static string ISO2LettersLanguage
	{
		get
		{
			SystemLanguage systemLanguage = Application.systemLanguage;
			switch (systemLanguage)
			{
			case SystemLanguage.Catalan:
				return "CA";
			case SystemLanguage.Chinese:
				return "ZH";
			default:
				if (systemLanguage == SystemLanguage.French)
				{
					return "FR";
				}
				if (systemLanguage == SystemLanguage.German)
				{
					return "DE";
				}
				if (systemLanguage == SystemLanguage.Japanese)
				{
					return "JA";
				}
				if (systemLanguage != SystemLanguage.Spanish)
				{
					return Application.systemLanguage.ToString().Substring(0, 2);
				}
				return "ES";
			case SystemLanguage.English:
				return "EN";
			}
		}
	}

	// Token: 0x17000B11 RID: 2833
	// (get) Token: 0x06005BDD RID: 23517 RVA: 0x001A1BE8 File Offset: 0x0019FDE8
	// (set) Token: 0x06005BDE RID: 23518 RVA: 0x001A1BF0 File Offset: 0x0019FDF0
	public UIFont CurrentNormalFontUsed { get; private set; }

	// Token: 0x06005BDF RID: 23519 RVA: 0x001A1BFC File Offset: 0x0019FDFC
	public void SetSupportedLanguagesNameList()
	{
		foreach (string text in this.SupportedLanguages)
		{
			string languageNameToShow = this.GetLanguageNameToShow(text);
			if (!this.SupportedLanguagesList.ContainsKey(languageNameToShow))
			{
				this.SupportedLanguagesList.Add(languageNameToShow, text);
			}
		}
	}

	// Token: 0x06005BE0 RID: 23520 RVA: 0x001A1C50 File Offset: 0x0019FE50
	public void SetLanguageNameTID(string language)
	{
		this.CurrentLanguageTID = this.GetLanguageNameToShow(language);
	}

	// Token: 0x06005BE1 RID: 23521 RVA: 0x001A1C60 File Offset: 0x0019FE60
	public void ChangeLanguage(string language)
	{
		this.SetLanguageNameTID(language);
		PlayerPrefs.SetString("LANGUAGE", language);
		PlayerPrefs.Save();
		this.CurrentLanguage = language;
	}

	// Token: 0x06005BE2 RID: 23522 RVA: 0x001A1C80 File Offset: 0x0019FE80
	public void FinishDownloadingCurrentLanguage()
	{
		this.SetLanguageFont(this.CurrentLanguage);
		if (this.LanguageChangedEvent != null)
		{
			this.LanguageChangedEvent();
		}
		if (this.LanguageFinishedChangingEvent != null)
		{
			this.LanguageFinishedChangingEvent();
		}
	}

	// Token: 0x06005BE3 RID: 23523 RVA: 0x001A1CC8 File Offset: 0x0019FEC8
	public string[] GetWord(string[] keys)
	{
		string[] array = new string[keys.Length];
		for (int i = 0; i < keys.Length; i++)
		{
			array[i] = this.GetWord(keys[i], keys[i]);
		}
		return array;
	}

	// Token: 0x06005BE4 RID: 23524 RVA: 0x001A1D04 File Offset: 0x0019FF04
	public UIFont GetLanguageFont(string lang)
	{
		switch (lang)
		{
		case "tw":
			return Resources.Load("Chinese/TradicionalChinese", typeof(UIFont)) as UIFont;
		case "zh":
			return Resources.Load("Chinese/Chinese", typeof(UIFont)) as UIFont;
		case "ja":
			return Resources.Load("Japanese/Japanese", typeof(UIFont)) as UIFont;
		case "ko":
			return Resources.Load("Korean/Korean", typeof(UIFont)) as UIFont;
		}
		return Resources.Load("Latin/Latin", typeof(UIFont)) as UIFont;
	}

	// Token: 0x06005BE5 RID: 23525 RVA: 0x001A1E10 File Offset: 0x001A0010
	public UIFont GetLanguageNameFont(string lang)
	{
		switch (lang)
		{
		case "zh_Hant":
			return Resources.Load("TradicionalChineseName", typeof(UIFont)) as UIFont;
		case "zh":
			return Resources.Load("ChineseName", typeof(UIFont)) as UIFont;
		case "ja":
			return Resources.Load("JapaneseName", typeof(UIFont)) as UIFont;
		case "ko":
			return Resources.Load("KoreanName", typeof(UIFont)) as UIFont;
		}
		return Resources.Load("LatinNames", typeof(UIFont)) as UIFont;
	}

	// Token: 0x06005BE6 RID: 23526 RVA: 0x001A1F1C File Offset: 0x001A011C
	private void SetLanguageFont(string lang)
	{
		this.CurrentNormalFontUsed = this.GetLanguageFont(lang);
	}

	// Token: 0x06005BE7 RID: 23527 RVA: 0x001A1F2C File Offset: 0x001A012C
	public string GetLanguageNameToShow(string lang)
	{
		switch (lang)
		{
		case "tw":
		case "zh_Hant":
			return "tid_language_tradicional_chinese";
		case "zh":
			return "tid_language_chinese";
		case "en":
			return "tid_language_english";
		case "fr":
			return "tid_language_french";
		case "tr":
			return "tid_language_turkish";
		case "it":
			return "tid_language_italian";
		case "ja":
			return "tid_language_japanese";
		case "ko":
			return "tid_language_korean";
		case "ru":
			return "tid_language_russian";
		case "es":
			return "tid_language_spanish";
		case "de":
			return "tid_language_german";
		case "pt":
		case "br":
			return "tid_language_portuguese";
		}
		return "tid_language_english";
	}

	// Token: 0x06005BE8 RID: 23528 RVA: 0x001A20A0 File Offset: 0x001A02A0
	public string GetWord(Error err, string defaultString = null)
	{
		string text = this.Localization.Get(err, defaultString);
		return (!string.IsNullOrEmpty(text)) ? text : string.Empty;
	}

	// Token: 0x06005BE9 RID: 23529 RVA: 0x001A20D4 File Offset: 0x001A02D4
	public string GetWord(string key, string defaultString = null)
	{
		string text = this.Localization.Get(key, defaultString);
		return (!string.IsNullOrEmpty(text)) ? text : string.Empty;
	}

	// Token: 0x06005BEA RID: 23530 RVA: 0x001A2108 File Offset: 0x001A0308
	public string GetCurrentLanguageLocalized()
	{
		return this.CurrentLanguageTID;
	}

	// Token: 0x06005BEB RID: 23531 RVA: 0x001A2110 File Offset: 0x001A0310
	public void InitializeCurrentLanguage()
	{
		if (PlayerPrefs.HasKey("LANGUAGE"))
		{
			string @string = PlayerPrefs.GetString("LANGUAGE");
			base.SetCurrentSupportedLang(@string);
		}
		this.SetLanguageNameTID(this.CurrentLanguage);
	}

	// Token: 0x04004C77 RID: 19575
	private const string LongEnglishIdentifier = "tid_language_english";

	// Token: 0x04004C78 RID: 19576
	private const string LongSpanishIdentifier = "tid_language_spanish";

	// Token: 0x04004C79 RID: 19577
	private const string LongGermanIdentifier = "tid_language_german";

	// Token: 0x04004C7A RID: 19578
	private const string LongFrenchIdentifier = "tid_language_french";

	// Token: 0x04004C7B RID: 19579
	private const string LongTurkishIdentifier = "tid_language_turkish";

	// Token: 0x04004C7C RID: 19580
	private const string LongItalianIdentifier = "tid_language_italian";

	// Token: 0x04004C7D RID: 19581
	private const string LongPortugueseIdentifier = "tid_language_portuguese";

	// Token: 0x04004C7E RID: 19582
	private const string LongRussianIdentifier = "tid_language_russian";

	// Token: 0x04004C7F RID: 19583
	private const string LongJapaneseIdentifier = "tid_language_japanese";

	// Token: 0x04004C80 RID: 19584
	private const string LongKoreanIdentifier = "tid_language_korean";

	// Token: 0x04004C81 RID: 19585
	private const string LongChineseIdentifier = "tid_language_chinese";

	// Token: 0x04004C82 RID: 19586
	private const string LongTradicionalChineseIdentifier = "tid_language_tradicional_chinese";

	// Token: 0x04004C83 RID: 19587
	private const string LanguageKey = "LANGUAGE";

	// Token: 0x04004C84 RID: 19588
	private string CurrentLanguageTID = "tid_language_english";

	// Token: 0x04004C85 RID: 19589
	public Dictionary<string, string> SupportedLanguagesList = new Dictionary<string, string>();

	// Token: 0x02000E97 RID: 3735
	// (Invoke) Token: 0x0600701A RID: 28698
	public delegate void LanguageFinishedChanging();

	// Token: 0x02000E98 RID: 3736
	// (Invoke) Token: 0x0600701E RID: 28702
	public delegate void LanguageChanged();
}
