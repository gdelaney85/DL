using System;
using UnityEngine;

namespace SocialPoint.Hardware
{
	// Token: 0x020004FE RID: 1278
	public class UnityAppInfo : IAppInfo
	{
		// Token: 0x170006B0 RID: 1712
		// (get) Token: 0x06002A71 RID: 10865 RVA: 0x000C3BF8 File Offset: 0x000C1DF8
		// (set) Token: 0x06002A72 RID: 10866 RVA: 0x000C3C00 File Offset: 0x000C1E00
		public string SeedId
		{
			get
			{
				return this._seedId;
			}
			set
			{
				this._seedId = value;
			}
		}

		// Token: 0x170006B1 RID: 1713
		// (get) Token: 0x06002A73 RID: 10867 RVA: 0x000C3C0C File Offset: 0x000C1E0C
		// (set) Token: 0x06002A74 RID: 10868 RVA: 0x000C3C14 File Offset: 0x000C1E14
		public string Id
		{
			get
			{
				return this._id;
			}
			set
			{
				this._id = value;
			}
		}

		// Token: 0x170006B2 RID: 1714
		// (get) Token: 0x06002A75 RID: 10869 RVA: 0x000C3C20 File Offset: 0x000C1E20
		// (set) Token: 0x06002A76 RID: 10870 RVA: 0x000C3C54 File Offset: 0x000C1E54
		public string Version
		{
			get
			{
				if (this._version == null)
				{
					return DateTime.UtcNow.ToString("yyMMddHHmm");
				}
				return this._version;
			}
			set
			{
				this._version = value;
			}
		}

		// Token: 0x170006B3 RID: 1715
		// (get) Token: 0x06002A77 RID: 10871 RVA: 0x000C3C60 File Offset: 0x000C1E60
		// (set) Token: 0x06002A78 RID: 10872 RVA: 0x000C3C68 File Offset: 0x000C1E68
		public string ShortVersion
		{
			get
			{
				return this._shortVersion;
			}
			set
			{
				this._shortVersion = value;
			}
		}

		// Token: 0x170006B4 RID: 1716
		// (get) Token: 0x06002A79 RID: 10873 RVA: 0x000C3C74 File Offset: 0x000C1E74
		// (set) Token: 0x06002A7A RID: 10874 RVA: 0x000C3FD4 File Offset: 0x000C21D4
		public string Language
		{
			get
			{
				if (this._language == null)
				{
					switch (Application.systemLanguage)
					{
					case SystemLanguage.Afrikaans:
						this._language = "af";
						break;
					case SystemLanguage.Arabic:
						this._language = "ar";
						break;
					case SystemLanguage.Basque:
						this._language = "eu";
						break;
					case SystemLanguage.Belarusian:
						this._language = "be";
						break;
					case SystemLanguage.Bulgarian:
						this._language = "bg";
						break;
					case SystemLanguage.Catalan:
						this._language = "ca";
						break;
					case SystemLanguage.Chinese:
						this._language = "zh";
						break;
					case SystemLanguage.Czech:
						this._language = "cs";
						break;
					case SystemLanguage.Danish:
						this._language = "da";
						break;
					case SystemLanguage.Dutch:
						this._language = "nl";
						break;
					case SystemLanguage.English:
						this._language = "en";
						break;
					case SystemLanguage.Estonian:
						this._language = "et";
						break;
					case SystemLanguage.Faroese:
						this._language = "fo";
						break;
					case SystemLanguage.Finnish:
						this._language = "fi";
						break;
					case SystemLanguage.French:
						this._language = "fr";
						break;
					case SystemLanguage.German:
						this._language = "de";
						break;
					case SystemLanguage.Greek:
						this._language = "el";
						break;
					case SystemLanguage.Hebrew:
						this._language = "he";
						break;
					case SystemLanguage.Hungarian:
						this._language = "hu";
						break;
					case SystemLanguage.Icelandic:
						this._language = "is";
						break;
					case SystemLanguage.Indonesian:
						this._language = "id";
						break;
					case SystemLanguage.Italian:
						this._language = "it";
						break;
					case SystemLanguage.Japanese:
						this._language = "ja";
						break;
					case SystemLanguage.Korean:
						this._language = "ko";
						break;
					case SystemLanguage.Latvian:
						this._language = "lv";
						break;
					case SystemLanguage.Lithuanian:
						this._language = "lo";
						break;
					case SystemLanguage.Norwegian:
						this._language = "no";
						break;
					case SystemLanguage.Polish:
						this._language = "pl";
						break;
					case SystemLanguage.Portuguese:
						this._language = "pt";
						break;
					case SystemLanguage.Romanian:
						this._language = "ro";
						break;
					case SystemLanguage.Russian:
						this._language = "ru";
						break;
					case SystemLanguage.SerboCroatian:
						this._language = "sr";
						break;
					case SystemLanguage.Slovak:
						this._language = "sk";
						break;
					case SystemLanguage.Slovenian:
						this._language = "sl";
						break;
					case SystemLanguage.Spanish:
						this._language = "es";
						break;
					case SystemLanguage.Swedish:
						this._language = "sv";
						break;
					case SystemLanguage.Thai:
						this._language = "th";
						break;
					case SystemLanguage.Turkish:
						this._language = "tr";
						break;
					case SystemLanguage.Ukrainian:
						this._language = "uk";
						break;
					case SystemLanguage.Vietnamese:
						this._language = "vi";
						break;
					default:
						this._language = string.Empty;
						break;
					}
				}
				return this._language;
			}
			set
			{
				this._language = value;
			}
		}

		// Token: 0x170006B5 RID: 1717
		// (get) Token: 0x06002A7B RID: 10875 RVA: 0x000C3FE0 File Offset: 0x000C21E0
		// (set) Token: 0x06002A7C RID: 10876 RVA: 0x000C3FE8 File Offset: 0x000C21E8
		public string Country
		{
			get
			{
				return this._country;
			}
			set
			{
				this._country = value;
			}
		}

		// Token: 0x06002A7D RID: 10877 RVA: 0x000C3FF4 File Offset: 0x000C21F4
		public override string ToString()
		{
			return this.ToString();
		}

		// Token: 0x04001E1A RID: 7706
		private string _seedId;

		// Token: 0x04001E1B RID: 7707
		private string _id;

		// Token: 0x04001E1C RID: 7708
		private string _version;

		// Token: 0x04001E1D RID: 7709
		private string _shortVersion;

		// Token: 0x04001E1E RID: 7710
		private string _language;

		// Token: 0x04001E1F RID: 7711
		private string _country = "ES";
	}
}
