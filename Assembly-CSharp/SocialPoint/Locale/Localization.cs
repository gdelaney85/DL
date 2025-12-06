using System;
using System.Collections.Generic;
using SocialPoint.Base;
using UnityEngine;

namespace SocialPoint.Locale
{
	// Token: 0x02000508 RID: 1288
	public class Localization
	{
		// Token: 0x06002AE2 RID: 10978 RVA: 0x000C5284 File Offset: 0x000C3484
		public Localization()
		{
			this.Debug = UnityEngine.Debug.isDebugBuild;
		}

		// Token: 0x170006D2 RID: 1746
		// (get) Token: 0x06002AE3 RID: 10979 RVA: 0x000C52B0 File Offset: 0x000C34B0
		public static Localization Default
		{
			get
			{
				if (Localization._defaultLocalization == null)
				{
					Localization._defaultLocalization = new Localization();
				}
				return Localization._defaultLocalization;
			}
		}

		// Token: 0x170006D3 RID: 1747
		// (get) Token: 0x06002AE4 RID: 10980 RVA: 0x000C52CC File Offset: 0x000C34CC
		public Dictionary<string, string> Strings
		{
			get
			{
				return this._strings;
			}
		}

		// Token: 0x170006D4 RID: 1748
		// (get) Token: 0x06002AE5 RID: 10981 RVA: 0x000C52D4 File Offset: 0x000C34D4
		// (set) Token: 0x06002AE6 RID: 10982 RVA: 0x000C52DC File Offset: 0x000C34DC
		public string Language
		{
			get
			{
				return this._language;
			}
			set
			{
				this._language = value;
			}
		}

		// Token: 0x06002AE7 RID: 10983 RVA: 0x000C52E8 File Offset: 0x000C34E8
		public string Get(string key, string defaultString = null)
		{
			string result;
			if (this._strings.TryGetValue(key, out result))
			{
				return result;
			}
			if (this.Fallback != null && this.Fallback.ContainsKey(key))
			{
				return this.Fallback.Get(key, null);
			}
			return string.IsNullOrEmpty(defaultString) ? this.GetDefault(defaultString, key) : defaultString;
		}

		// Token: 0x06002AE8 RID: 10984 RVA: 0x000C5350 File Offset: 0x000C3550
		public string Get(Error err, string defaultString = null)
		{
			if (!string.IsNullOrEmpty(err.ClientLocalize) && this.ContainsKey(err.ClientLocalize))
			{
				return this.Get(err.ClientLocalize, err.ClientMsg);
			}
			if (!this.Debug && !string.IsNullOrEmpty(err.ClientMsg))
			{
				return err.ClientMsg;
			}
			return this.GetDefault(defaultString, err.ClientLocalize);
		}

		// Token: 0x06002AE9 RID: 10985 RVA: 0x000C53C0 File Offset: 0x000C35C0
		private string GetDefault(string defaultString, string key = null)
		{
			if (this.Debug && !string.IsNullOrEmpty(key))
			{
				return string.Format("{0}<{1}>", this.Language, key);
			}
			return defaultString;
		}

		// Token: 0x06002AEA RID: 10986 RVA: 0x000C53EC File Offset: 0x000C35EC
		public void Clear()
		{
			this._strings.Clear();
		}

		// Token: 0x06002AEB RID: 10987 RVA: 0x000C53FC File Offset: 0x000C35FC
		public bool ContainsKey(string key)
		{
			return this._strings.ContainsKey(key);
		}

		// Token: 0x06002AEC RID: 10988 RVA: 0x000C540C File Offset: 0x000C360C
		public void Set(string key, string value)
		{
			this._strings[key] = value;
		}

		// Token: 0x06002AED RID: 10989 RVA: 0x000C541C File Offset: 0x000C361C
		public void Add(Localization other)
		{
			foreach (KeyValuePair<string, string> keyValuePair in other._strings)
			{
				this.Set(keyValuePair.Key, keyValuePair.Value);
			}
		}

		// Token: 0x06002AEE RID: 10990 RVA: 0x000C5490 File Offset: 0x000C3690
		public override string ToString()
		{
			return base.ToString() + string.Format(" ({0} elements)", this._strings.Count);
		}

		// Token: 0x04001E3B RID: 7739
		public const string EnglishIdentifier = "en";

		// Token: 0x04001E3C RID: 7740
		public const string SpanishIdentifier = "es";

		// Token: 0x04001E3D RID: 7741
		public const string GermanIdentifier = "de";

		// Token: 0x04001E3E RID: 7742
		public const string FrenchIdentifier = "fr";

		// Token: 0x04001E3F RID: 7743
		public const string TurkishIdentifier = "tr";

		// Token: 0x04001E40 RID: 7744
		public const string ItalianIdentifier = "it";

		// Token: 0x04001E41 RID: 7745
		public const string PortugueseIdentifier = "pt";

		// Token: 0x04001E42 RID: 7746
		public const string RussianIdentifier = "ru";

		// Token: 0x04001E43 RID: 7747
		public const string JapaneseIdentifier = "ja";

		// Token: 0x04001E44 RID: 7748
		public const string KoreanIdentifier = "ko";

		// Token: 0x04001E45 RID: 7749
		public const string BrasilianIdentifier = "br";

		// Token: 0x04001E46 RID: 7750
		public const string GalicianIdentifier = "gl";

		// Token: 0x04001E47 RID: 7751
		public const string BasqueIdentifier = "eu";

		// Token: 0x04001E48 RID: 7752
		public const string CatalanIdentifier = "ca";

		// Token: 0x04001E49 RID: 7753
		public const string SimplifiedChineseIdentifier = "zh";

		// Token: 0x04001E4A RID: 7754
		public const string TraditionalChineseIdentifier = "zh_Hant";

		// Token: 0x04001E4B RID: 7755
		private const string DefaultFormat = "{0}<{1}>";

		// Token: 0x04001E4C RID: 7756
		private static Localization _defaultLocalization;

		// Token: 0x04001E4D RID: 7757
		public Localization Fallback;

		// Token: 0x04001E4E RID: 7758
		private readonly Dictionary<string, string> _strings = new Dictionary<string, string>();

		// Token: 0x04001E4F RID: 7759
		public bool Debug;

		// Token: 0x04001E50 RID: 7760
		private string _language = string.Empty;
	}
}
