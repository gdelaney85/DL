using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Text;
using SocialPoint.AppEvents;
using SocialPoint.Attributes;
using SocialPoint.Hardware;
using SocialPoint.IO;
using SocialPoint.Network;

namespace SocialPoint.Locale
{
	// Token: 0x02000509 RID: 1289
	public class LocalizationManager : IDisposable, ILocalizationManager
	{
		// Token: 0x06002AEF RID: 10991 RVA: 0x000C54B8 File Offset: 0x000C36B8
		public LocalizationManager(IHttpClient httpClient, IAppInfo appInfo, Localization locale = null, LocalizationManager.CsvMode csvMode = LocalizationManager.CsvMode.WriteCsvWithAllSupportedLanguages, LocalizationManager.CsvLoadedDelegate csvLoaded = null)
		{
			this._httpClient = httpClient;
			this._appInfo = appInfo;
			this._writeCsv = (csvMode == LocalizationManager.CsvMode.WriteCsv || csvMode == LocalizationManager.CsvMode.WriteCsvWithAllSupportedLanguages);
			this._loadAllSupportedLanguagesCsv = (csvMode == LocalizationManager.CsvMode.WriteCsvWithAllSupportedLanguages);
			this.CsvLoaded = csvLoaded;
			if (this._httpClient == null)
			{
				throw new ArgumentNullException("httpClient", "httpClient cannot be null or empty!");
			}
			if (this._appInfo == null)
			{
				throw new ArgumentNullException("appInfo", "appInfo cannot be null or empty!");
			}
			this._localization = locale;
			if (this._localization == null)
			{
				this._localization = Localization.Default;
			}
			this.SetCurrentSupportedLang(this._currentLanguage);
			PathsManager.CallOnLoaded(new Action(this.Init));
		}

		// Token: 0x1400003C RID: 60
		// (add) Token: 0x06002AF1 RID: 10993 RVA: 0x000C5664 File Offset: 0x000C3864
		// (remove) Token: 0x06002AF2 RID: 10994 RVA: 0x000C5680 File Offset: 0x000C3880
		public event Action Loaded = delegate()
		{
		};

		// Token: 0x170006D5 RID: 1749
		// (get) Token: 0x06002AF3 RID: 10995 RVA: 0x000C569C File Offset: 0x000C389C
		// (set) Token: 0x06002AF4 RID: 10996 RVA: 0x000C56E0 File Offset: 0x000C38E0
		public string FallbackLanguage
		{
			get
			{
				if (string.IsNullOrEmpty(this._fallbackLanguage) && this.Location.EnvironmentId == "prod")
				{
					return "en";
				}
				return this._fallbackLanguage;
			}
			set
			{
				this._fallbackLanguage = value;
			}
		}

		// Token: 0x170006D6 RID: 1750
		// (get) Token: 0x06002AF5 RID: 10997 RVA: 0x000C56EC File Offset: 0x000C38EC
		// (set) Token: 0x06002AF6 RID: 10998 RVA: 0x000C56F4 File Offset: 0x000C38F4
		public string[] SupportedLanguages
		{
			get
			{
				return this._supportedLanguages;
			}
			set
			{
				this._supportedLanguages = value;
			}
		}

		// Token: 0x170006D7 RID: 1751
		// (get) Token: 0x06002AF7 RID: 10999 RVA: 0x000C5700 File Offset: 0x000C3900
		// (set) Token: 0x06002AF8 RID: 11000 RVA: 0x000C5708 File Offset: 0x000C3908
		public CultureInfo CurrentCultureInfo { get; private set; }

		// Token: 0x170006D8 RID: 1752
		// (get) Token: 0x06002AF9 RID: 11001 RVA: 0x000C5714 File Offset: 0x000C3914
		// (set) Token: 0x06002AFA RID: 11002 RVA: 0x000C571C File Offset: 0x000C391C
		public CultureInfo SelectedCultureInfo { get; private set; }

		// Token: 0x170006D9 RID: 1753
		// (get) Token: 0x06002AFB RID: 11003 RVA: 0x000C5728 File Offset: 0x000C3928
		public LocalizationManager.LocationData Location
		{
			get
			{
				if (this._location == null)
				{
					this._location = new LocalizationManager.LocationData();
				}
				return this._location;
			}
		}

		// Token: 0x170006DA RID: 1754
		// (get) Token: 0x06002AFC RID: 11004 RVA: 0x000C5748 File Offset: 0x000C3948
		// (set) Token: 0x06002AFD RID: 11005 RVA: 0x000C5768 File Offset: 0x000C3968
		public Localization Localization
		{
			get
			{
				if (this._localization == null)
				{
					this._localization = Localization.Default;
				}
				return this._localization;
			}
			set
			{
				if (this._localization != value)
				{
					this._localization = value;
					this.UpdateCurrentLanguage();
				}
			}
		}

		// Token: 0x170006DB RID: 1755
		// (get) Token: 0x06002AFE RID: 11006 RVA: 0x000C5784 File Offset: 0x000C3984
		// (set) Token: 0x06002AFF RID: 11007 RVA: 0x000C578C File Offset: 0x000C398C
		public string CurrentLanguage
		{
			get
			{
				return this._currentLanguage;
			}
			set
			{
				string currentLanguage = this._currentLanguage;
				this.SetCurrentSupportedLang(value);
				if (currentLanguage != this._currentLanguage)
				{
					this.UpdateCurrentLanguage();
				}
			}
		}

		// Token: 0x170006DC RID: 1756
		// (get) Token: 0x06002B00 RID: 11008 RVA: 0x000C57C0 File Offset: 0x000C39C0
		public string SelectedLanguage
		{
			get
			{
				return this._selectedLanguage;
			}
		}

		// Token: 0x170006DD RID: 1757
		// (get) Token: 0x06002B01 RID: 11009 RVA: 0x000C57C8 File Offset: 0x000C39C8
		// (set) Token: 0x06002B02 RID: 11010 RVA: 0x000C57D0 File Offset: 0x000C39D0
		public IAppEvents AppEvents
		{
			get
			{
				return this._appEvents;
			}
			set
			{
				if (this._appEvents != null)
				{
					this._appEvents.UnregisterGameWasLoaded(new Action(this.OnGameWasLoaded));
				}
				this._appEvents = value;
				if (this._appEvents != null)
				{
					this._appEvents.RegisterGameWasLoaded(0, new Action(this.OnGameWasLoaded));
				}
			}
		}

		// Token: 0x170006DE RID: 1758
		// (get) Token: 0x06002B03 RID: 11011 RVA: 0x000C582C File Offset: 0x000C3A2C
		// (set) Token: 0x06002B04 RID: 11012 RVA: 0x000C5834 File Offset: 0x000C3A34
		public bool SaveCSVFile { get; set; }

		// Token: 0x170006DF RID: 1759
		// (get) Token: 0x06002B05 RID: 11013 RVA: 0x000C5840 File Offset: 0x000C3A40
		// (set) Token: 0x06002B06 RID: 11014 RVA: 0x000C5848 File Offset: 0x000C3A48
		public bool CopyAllFilesToBundleFolder { get; set; }

		// Token: 0x06002B07 RID: 11015 RVA: 0x000C5854 File Offset: 0x000C3A54
		private void OnGameWasLoaded()
		{
			this.Load();
		}

		// Token: 0x06002B08 RID: 11016 RVA: 0x000C585C File Offset: 0x000C3A5C
		protected void SetCurrentSupportedLang(string lang)
		{
			this._currentLanguage = this.GetSupportedLanguage(lang);
		}

		// Token: 0x06002B09 RID: 11017 RVA: 0x000C586C File Offset: 0x000C3A6C
		public virtual void Dispose()
		{
			if (this._httpConn != null)
			{
				this._httpConn.Cancel();
				this._httpConn = null;
			}
			this._running = false;
			if (this._appEvents != null)
			{
				this._appEvents.UnregisterGameWasLoaded(new Action(this.OnGameWasLoaded));
			}
		}

		// Token: 0x06002B0A RID: 11018 RVA: 0x000C58C0 File Offset: 0x000C3AC0
		private void Init()
		{
			this._cachePath = Path.Combine(PathsManager.PersistentDataPath, "localization");
			FileUtils.CreateDirectory(this._cachePath);
			this._bundlePath = Path.Combine(PathsManager.StreamingAssetsPath, this.BundleDir);
		}

		// Token: 0x06002B0B RID: 11019 RVA: 0x000C5904 File Offset: 0x000C3B04
		public void Load()
		{
			if (this._running)
			{
				return;
			}
			this._running = true;
			this.LoadCurrentLanguage();
			this.CopyAllFilesToBundleFolder = false;
			if (this.CopyAllFilesToBundleFolder)
			{
				this.DownloadSupportedLanguages(new Action(this.LoadCurrentLanguage), null);
			}
			else
			{
				this.DownloadCurrentLanguage();
			}
		}

		// Token: 0x06002B0C RID: 11020 RVA: 0x000C595C File Offset: 0x000C3B5C
		private void UpdateCurrentLanguage()
		{
			if (this._running)
			{
				this.DownloadCurrentLanguage();
			}
			else
			{
				this.LoadCurrentLanguage();
			}
		}

		// Token: 0x06002B0D RID: 11021 RVA: 0x000C597C File Offset: 0x000C3B7C
		private void DownloadSupportedLanguages(Action finish, IDictionary<string, Localization> locales = null)
		{
			if (locales == null)
			{
				locales = new Dictionary<string, Localization>();
			}
			if (!this._running || locales.Count >= this._supportedLanguages.Length)
			{
				this.OnLanguagesLoaded(locales);
				if (finish != null)
				{
					finish();
				}
				return;
			}
			string lang = this._supportedLanguages[locales.Count];
			string orglang = lang;
			lang = LocalizationManager.FixLanguage(lang);
			this.DownloadLocalization(lang, delegate
			{
				Localization localization = new Localization();
				this.LoadLocalizationData(localization, lang);
				locales[orglang] = localization;
				this.DownloadSupportedLanguages(finish, locales);
			});
		}

		// Token: 0x06002B0E RID: 11022 RVA: 0x000C5A50 File Offset: 0x000C3C50
		private void OnLanguagesLoaded(IDictionary<string, Localization> locales)
		{
			if (this._writeCsv)
			{
				if (this._loadAllSupportedLanguagesCsv)
				{
					foreach (string text in this.SupportedLanguages)
					{
						if (!locales.ContainsKey(text))
						{
							Localization localization = new Localization();
							if (this.LoadLocalizationData(localization, text))
							{
								locales[text] = localization;
							}
						}
					}
				}
				string s = LocalizationManager.LocalizationsToCsv(locales);
				if (this.CsvLoaded != null)
				{
					byte[] bytes = Encoding.UTF8.GetBytes(s);
					this.CsvLoaded(bytes);
				}
			}
			this.Loaded();
		}

		// Token: 0x06002B0F RID: 11023 RVA: 0x000C5AF4 File Offset: 0x000C3CF4
		private void DownloadCurrentLanguage()
		{
			if (this._localization == null)
			{
				return;
			}
			this.DownloadLocalization(this.FallbackLanguage, delegate
			{
				this.DownloadLocalization(this.CurrentLanguage, new Action(this.LoadCurrentLanguage));
			});
		}

		// Token: 0x06002B10 RID: 11024 RVA: 0x000C5B28 File Offset: 0x000C3D28
		private void LoadCurrentLanguage()
		{
			if (this._localization == null)
			{
				return;
			}
			string fallbackLanguage = this.FallbackLanguage;
			if (!string.IsNullOrEmpty(fallbackLanguage))
			{
				this._localization.Fallback = new Localization();
				this.LoadLocalizationData(this._localization.Fallback, fallbackLanguage);
			}
			this.LoadLocalizationData(this._localization, this.CurrentLanguage);
			Dictionary<string, Localization> dictionary = new Dictionary<string, Localization>();
			dictionary[this.CurrentLanguage] = this._localization;
			this.OnLanguagesLoaded(dictionary);
		}

		// Token: 0x06002B11 RID: 11025 RVA: 0x000C5BA8 File Offset: 0x000C3DA8
		private static string LocalizationsToCsv(IDictionary<string, Localization> locales)
		{
			HashSet<string> hashSet = null;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("KEY");
			stringBuilder.Append(",");
			foreach (KeyValuePair<string, Localization> keyValuePair in locales)
			{
				string key = keyValuePair.Key;
				stringBuilder.Append(key);
				stringBuilder.Append(",");
				if (hashSet == null)
				{
					hashSet = new HashSet<string>(keyValuePair.Value.Strings.Keys);
					if (keyValuePair.Value.Fallback != null)
					{
						foreach (string item in keyValuePair.Value.Fallback.Strings.Keys)
						{
							if (!hashSet.Contains(item))
							{
								hashSet.Add(item);
							}
						}
					}
				}
			}
			stringBuilder.Remove(stringBuilder.Length - 1, 1);
			stringBuilder.AppendLine();
			foreach (string text in hashSet)
			{
				stringBuilder.Append(text);
				stringBuilder.Append(",");
				foreach (KeyValuePair<string, Localization> keyValuePair2 in locales)
				{
					string text2 = keyValuePair2.Value.Get(text, string.Empty);
					text2 = text2.Replace("\n", "\\n");
					text2 = text2.Replace("\t", "\\t");
					stringBuilder.Append("\"" + text2 + "\"");
					stringBuilder.Append(",");
				}
				stringBuilder.Remove(stringBuilder.Length - 1, 1);
				stringBuilder.AppendLine();
			}
			stringBuilder.Remove(stringBuilder.Length - 1, 1);
			stringBuilder.AppendLine();
			return stringBuilder.ToString();
		}

		// Token: 0x06002B12 RID: 11026 RVA: 0x000C5E3C File Offset: 0x000C403C
		private bool LoadLocalizationData(Localization locale, string lang)
		{
			locale.Clear();
			locale.Language = lang;
			bool flag = true;
			string text = this.FindLocalizationFile(lang);
			if (string.IsNullOrEmpty(text))
			{
				text = Path.Combine(this._bundlePath, lang + ".json");
				flag = false;
			}
			if (!FileUtils.Exists(text))
			{
				return false;
			}
			byte[] array = FileUtils.ReadAllBytes(text);
			AttrList attrList = null;
			try
			{
				attrList = new JsonAttrParser().Parse(array).AssertList;
			}
			catch (SerializationException)
			{
				if (flag)
				{
					FileUtils.Delete(text);
				}
			}
			if (attrList == null)
			{
				return false;
			}
			foreach (Attr attr in attrList)
			{
				foreach (KeyValuePair<string, Attr> keyValuePair in attr.AssertDic)
				{
					string text2 = keyValuePair.Value.AsValue.ToString();
					text2 = text2.Replace("\\n", "\n");
					text2 = text2.Replace("\\t", "\t");
					locale.Set(keyValuePair.Key, text2);
				}
			}
			if (this.CopyAllFilesToBundleFolder)
			{
				string path = Path.Combine(this._bundlePath, lang + ".json");
				FileUtils.WriteAllBytes(path, array);
			}
			return true;
		}

		// Token: 0x06002B13 RID: 11027 RVA: 0x000C6000 File Offset: 0x000C4200
		private string GetLocalizationPathPrefix(string lang)
		{
			return Path.Combine(this._cachePath, this._location.Format("<PROJ>_localization_<PLAT>_<ENV>_<LANG>_", lang));
		}

		// Token: 0x06002B14 RID: 11028 RVA: 0x000C6020 File Offset: 0x000C4220
		private string FindLocalizationFile(string lang)
		{
			string[] filesInDirectory = FileUtils.GetFilesInDirectory(this._cachePath);
			if (filesInDirectory == null)
			{
				return string.Empty;
			}
			string localizationPathPrefix = this.GetLocalizationPathPrefix(lang);
			foreach (string text in filesInDirectory)
			{
				string b = Path.GetExtension(text).ToLower();
				if (!(".json" != b))
				{
					if (text.Contains(localizationPathPrefix))
					{
						return text;
					}
				}
			}
			return string.Empty;
		}

		// Token: 0x06002B15 RID: 11029 RVA: 0x000C60A8 File Offset: 0x000C42A8
		private void DownloadLocalization(string lang, Action finish)
		{
			if (string.IsNullOrEmpty(lang))
			{
				if (finish != null)
				{
					finish();
				}
				return;
			}
			string url = this._location.GetUrl(lang);
			HttpRequest httpRequest = new HttpRequest(url, HttpRequest.MethodType.GET);
			string etag = this.FindLanguageEtag(lang);
			if (!string.IsNullOrEmpty(etag))
			{
				httpRequest.AddHeader("If-None-Match", "\"" + etag + "\"");
			}
			httpRequest.AcceptCompressed = true;
			httpRequest.Timeout = this.Timeout;
			this._httpConn = this._httpClient.Send(httpRequest, delegate(HttpResponse resp)
			{
				this.OnLocalizationDownload(resp, lang, etag, finish);
			});
		}

		// Token: 0x06002B16 RID: 11030 RVA: 0x000C6184 File Offset: 0x000C4384
		private void OnLocalizationDownload(HttpResponse resp, string lang, string oldEtag, Action finish)
		{
			this._httpConn = null;
			if (resp.StatusCode == 304 || resp.HasError)
			{
				if (finish != null)
				{
					finish();
				}
				return;
			}
			string text;
			if (resp.Headers.TryGetValue("Etag", out text))
			{
				text = text.Replace("\"", string.Empty);
			}
			byte[] body = resp.Body;
			if (body == null || body.Length == 0 || string.IsNullOrEmpty(text))
			{
				if (finish != null)
				{
					finish();
				}
				return;
			}
			string localizationPathPrefix = this.GetLocalizationPathPrefix(lang);
			string text2 = localizationPathPrefix + text + ".json";
			string path = localizationPathPrefix + oldEtag + ".json";
			FileUtils.WriteAllBytes(text2, body);
			if (!string.IsNullOrEmpty(oldEtag) && oldEtag != text2 && FileUtils.Exists(path))
			{
				FileUtils.Delete(path);
			}
			if (finish != null)
			{
				finish();
			}
		}

		// Token: 0x06002B17 RID: 11031 RVA: 0x000C627C File Offset: 0x000C447C
		private static string FixLanguage(string lang)
		{
			switch (lang)
			{
			case "ca":
			case "eu":
			case "gl":
				return "es";
			case "pt":
				return "br";
			case "zh_Hant":
				return "tw";
			case "zh":
				return "zh";
			}
			return lang;
		}

		// Token: 0x06002B18 RID: 11032 RVA: 0x000C6338 File Offset: 0x000C4538
		private string GetSupportedLanguage(string lang = null)
		{
			string text = null;
			if (string.IsNullOrEmpty(lang))
			{
				lang = this._appInfo.Language;
				lang = lang.ToLower();
			}
			List<string> list = new List<string>(this._supportedLanguages);
			this._selectedLanguage = lang;
			this.SelectedCultureInfo = LocalizationManager.GetCultureInfo(this._selectedLanguage);
			string text2 = LocalizationManager.FixLanguage(lang);
			if (list.Contains(lang) || list.Contains(text2))
			{
				text = text2;
			}
			if (string.IsNullOrEmpty(text))
			{
				int num = lang.LastIndexOf('-');
				if (num >= 0)
				{
					string text3 = lang.Substring(0, num);
					text2 = LocalizationManager.FixLanguage(text3);
					if (list.Contains(text3) || list.Contains(text2))
					{
						text = text2;
					}
				}
			}
			if (string.IsNullOrEmpty(text))
			{
				text = "en";
			}
			this.CurrentCultureInfo = LocalizationManager.GetCultureInfo(text);
			return text;
		}

		// Token: 0x06002B19 RID: 11033 RVA: 0x000C6414 File Offset: 0x000C4614
		private static CultureInfo GetCultureInfo(string lang)
		{
			switch (lang)
			{
			case "en":
				return new CultureInfo("en-US");
			case "fr":
				return new CultureInfo("fr-FR");
			case "tr":
				return new CultureInfo("tr-TR");
			case "it":
				return new CultureInfo("it-IT");
			case "ja":
				return new CultureInfo("ja-JP");
			case "ko":
				return new CultureInfo("ko-KR");
			case "ru":
				return new CultureInfo("ru-RU");
			case "es":
			case "ca":
			case "gl":
			case "eu":
				return new CultureInfo("es-ES");
			case "de":
				return new CultureInfo("de-DE");
			case "pt":
				return new CultureInfo("pt-PT");
			case "br":
				return new CultureInfo("pt-BR");
			case "zh":
			case "zh_Hant":
			case "tw":
				return new CultureInfo("zh-CN");
			}
			return CultureInfo.CurrentCulture;
		}

		// Token: 0x06002B1A RID: 11034 RVA: 0x000C65E8 File Offset: 0x000C47E8
		private string FindLanguageEtag(string lang)
		{
			string text = this.FindLocalizationFile(lang);
			if (!string.IsNullOrEmpty(text))
			{
				int num = text.LastIndexOf("_");
				int num2 = text.LastIndexOf(".");
				if (num != -1 && num2 != -1)
				{
					return text.Substring(num + 1, num2 - num - 1);
				}
			}
			return string.Empty;
		}

		// Token: 0x04001E51 RID: 7761
		private const string JsonExtension = ".json";

		// Token: 0x04001E52 RID: 7762
		private const string EtagHeader = "Etag";

		// Token: 0x04001E53 RID: 7763
		private const string IfNoneMatchHeader = "If-None-Match";

		// Token: 0x04001E54 RID: 7764
		private const string FilePrefixFormat = "<PROJ>_localization_<PLAT>_<ENV>_<LANG>_";

		// Token: 0x04001E55 RID: 7765
		private const string CsvSeparator = ",";

		// Token: 0x04001E56 RID: 7766
		public const string SimplifiedChineseServerIdentifier = "zh";

		// Token: 0x04001E57 RID: 7767
		public const string TraditionalChineseServerIdentifier = "tw";

		// Token: 0x04001E58 RID: 7768
		public const string EnglishUSIdentifier = "en-US";

		// Token: 0x04001E59 RID: 7769
		public const string SpanishESIdentifier = "es-ES";

		// Token: 0x04001E5A RID: 7770
		public const string PortugueseBRIdentifier = "pt-BR";

		// Token: 0x04001E5B RID: 7771
		public const string PortuguesePTIdentifier = "pt-PT";

		// Token: 0x04001E5C RID: 7772
		public const string FrenchFRIdentifier = "fr-FR";

		// Token: 0x04001E5D RID: 7773
		public const string TurkishTRIdentifier = "tr-TR";

		// Token: 0x04001E5E RID: 7774
		public const string ItalianITIdentifier = "it-IT";

		// Token: 0x04001E5F RID: 7775
		public const string JapaneseJPIdentifier = "ja-JP";

		// Token: 0x04001E60 RID: 7776
		public const string KoreanKRIdentifier = "ko-KR";

		// Token: 0x04001E61 RID: 7777
		public const string RussianRUIdentifier = "ru-RU";

		// Token: 0x04001E62 RID: 7778
		public const string GermanDEIdentifier = "de-DE";

		// Token: 0x04001E63 RID: 7779
		public const string ChineseCNIdentifier = "zh-CN";

		// Token: 0x04001E64 RID: 7780
		public const float DefaultTimeout = 20f;

		// Token: 0x04001E65 RID: 7781
		public const string DefaultBundleDir = "localization";

		// Token: 0x04001E66 RID: 7782
		private string _cachePath;

		// Token: 0x04001E67 RID: 7783
		private string _bundlePath;

		// Token: 0x04001E68 RID: 7784
		private IHttpClient _httpClient;

		// Token: 0x04001E69 RID: 7785
		private IAppInfo _appInfo;

		// Token: 0x04001E6A RID: 7786
		private bool _running;

		// Token: 0x04001E6B RID: 7787
		private IHttpConnection _httpConn;

		// Token: 0x04001E6C RID: 7788
		private bool _writeCsv = true;

		// Token: 0x04001E6D RID: 7789
		private bool _loadAllSupportedLanguagesCsv = true;

		// Token: 0x04001E6E RID: 7790
		public float Timeout = 20f;

		// Token: 0x04001E6F RID: 7791
		public string BundleDir = "localization";

		// Token: 0x04001E70 RID: 7792
		private string _fallbackLanguage;

		// Token: 0x04001E71 RID: 7793
		public static readonly string[] DefaultSupportedLanguages = new string[]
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
			"zh_Hant",
			"ru",
			"ca",
			"gl",
			"eu"
		};

		// Token: 0x04001E72 RID: 7794
		private string[] _supportedLanguages = LocalizationManager.DefaultSupportedLanguages;

		// Token: 0x04001E73 RID: 7795
		private LocalizationManager.CsvLoadedDelegate CsvLoaded;

		// Token: 0x04001E74 RID: 7796
		private LocalizationManager.LocationData _location;

		// Token: 0x04001E75 RID: 7797
		private Localization _localization;

		// Token: 0x04001E76 RID: 7798
		private string _currentLanguage;

		// Token: 0x04001E77 RID: 7799
		private string _selectedLanguage;

		// Token: 0x04001E78 RID: 7800
		private IAppEvents _appEvents;

		// Token: 0x0200050A RID: 1290
		public class LocationData
		{
			// Token: 0x06002B1E RID: 11038 RVA: 0x000C66A4 File Offset: 0x000C48A4
			public string Format(string pattern, string lang)
			{
				pattern = pattern.Replace("<PROJ>", this.ProjectId);
				pattern = pattern.Replace("<PLAT>", this.Platform);
				pattern = pattern.Replace("<ENV>", this.EnvironmentId);
				pattern = pattern.Replace("<KEY>", this.SecretKey);
				pattern = pattern.Replace("<LANG>", lang);
				return pattern;
			}

			// Token: 0x06002B1F RID: 11039 RVA: 0x000C670C File Offset: 0x000C490C
			public string GetUrl(string lang)
			{
				return this.Format("http://sp-translations.socialpointgames.com/deploy/<PROJ>/<PLAT>/<ENV>/<PROJ>_<PLAT>_<LANG>_<ENV>_<KEY>.json", lang);
			}

			// Token: 0x04001E81 RID: 7809
			public const string DevEnvironmentId = "dev";

			// Token: 0x04001E82 RID: 7810
			public const string ProdEnvironmentId = "prod";

			// Token: 0x04001E83 RID: 7811
			public const string DefaultProjectId = "dc";

			// Token: 0x04001E84 RID: 7812
			public const string DefaultPlatform = "ios";

			// Token: 0x04001E85 RID: 7813
			public const string DefaultEnvironmentId = "prod";

			// Token: 0x04001E86 RID: 7814
			public const string DefaultSecretKey = "wetd46pWuR8J5CmS";

			// Token: 0x04001E87 RID: 7815
			private const string UrlFormat = "http://sp-translations.socialpointgames.com/deploy/<PROJ>/<PLAT>/<ENV>/<PROJ>_<PLAT>_<LANG>_<ENV>_<KEY>.json";

			// Token: 0x04001E88 RID: 7816
			private const string ProjectIdPlaceholder = "<PROJ>";

			// Token: 0x04001E89 RID: 7817
			private const string PlatformPlaceholder = "<PLAT>";

			// Token: 0x04001E8A RID: 7818
			private const string EnvionmentIdPlaceholder = "<ENV>";

			// Token: 0x04001E8B RID: 7819
			private const string SecretKeyPlaceholder = "<KEY>";

			// Token: 0x04001E8C RID: 7820
			private const string LanguagePlaceholder = "<LANG>";

			// Token: 0x04001E8D RID: 7821
			public string ProjectId = "dc";

			// Token: 0x04001E8E RID: 7822
			public string EnvironmentId = "prod";

			// Token: 0x04001E8F RID: 7823
			public string SecretKey = "wetd46pWuR8J5CmS";

			// Token: 0x04001E90 RID: 7824
			public string Platform = "ios";
		}

		// Token: 0x0200050B RID: 1291
		public enum CsvMode
		{
			// Token: 0x04001E92 RID: 7826
			WriteCsv,
			// Token: 0x04001E93 RID: 7827
			WriteCsvWithAllSupportedLanguages,
			// Token: 0x04001E94 RID: 7828
			NoCsv
		}

		// Token: 0x02000E61 RID: 3681
		// (Invoke) Token: 0x06006F42 RID: 28482
		public delegate void CsvLoadedDelegate(byte[] bytes);
	}
}
