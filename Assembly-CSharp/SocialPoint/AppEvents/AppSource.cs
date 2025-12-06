using System;
using System.Collections.Generic;
using SocialPoint.Utils;

namespace SocialPoint.AppEvents
{
	// Token: 0x0200043E RID: 1086
	public class AppSource
	{
		// Token: 0x060023F5 RID: 9205 RVA: 0x000ACB38 File Offset: 0x000AAD38
		public AppSource()
		{
		}

		// Token: 0x060023F6 RID: 9206 RVA: 0x000ACB40 File Offset: 0x000AAD40
		public AppSource(string sourceString)
		{
			try
			{
				this._uri = new Uri(sourceString);
			}
			catch (UriFormatException)
			{
				this._uri = this.CreateUriFromSource(sourceString);
			}
		}

		// Token: 0x060023F7 RID: 9207 RVA: 0x000ACB94 File Offset: 0x000AAD94
		public AppSource(IDictionary<string, string> sourceParameters)
		{
			this._uri = this.CreateUriFromSource(sourceParameters);
		}

		// Token: 0x1700058F RID: 1423
		// (get) Token: 0x060023F9 RID: 9209 RVA: 0x000ACC90 File Offset: 0x000AAE90
		public string Uri
		{
			get
			{
				return (!(this._uri != null)) ? string.Empty : this._uri.ToString();
			}
		}

		// Token: 0x17000590 RID: 1424
		// (get) Token: 0x060023FA RID: 9210 RVA: 0x000ACCC4 File Offset: 0x000AAEC4
		public string Scheme
		{
			get
			{
				return (!(this._uri != null)) ? string.Empty : this._uri.Scheme;
			}
		}

		// Token: 0x17000591 RID: 1425
		// (get) Token: 0x060023FB RID: 9211 RVA: 0x000ACCF8 File Offset: 0x000AAEF8
		public string QueryString
		{
			get
			{
				return (!(this._uri != null)) ? string.Empty : this._uri.Query;
			}
		}

		// Token: 0x17000592 RID: 1426
		// (get) Token: 0x060023FC RID: 9212 RVA: 0x000ACD2C File Offset: 0x000AAF2C
		public Dictionary<string, string> Parameters
		{
			get
			{
				return StringUtils.QueryToDictionary(this.QueryString);
			}
		}

		// Token: 0x17000593 RID: 1427
		// (get) Token: 0x060023FD RID: 9213 RVA: 0x000ACD3C File Offset: 0x000AAF3C
		public bool Empty
		{
			get
			{
				return this.Uri == null || this.Uri.Length == 0;
			}
		}

		// Token: 0x060023FE RID: 9214 RVA: 0x000ACD68 File Offset: 0x000AAF68
		private static bool IsCustomScheme(string scheme)
		{
			return AppSource.CustomSchemes.Contains(scheme);
		}

		// Token: 0x060023FF RID: 9215 RVA: 0x000ACD78 File Offset: 0x000AAF78
		public bool IsCustomScheme()
		{
			return AppSource.IsCustomScheme(this.Scheme);
		}

		// Token: 0x06002400 RID: 9216 RVA: 0x000ACD88 File Offset: 0x000AAF88
		private Uri CreateUriFromSource(string sourceString)
		{
			return this.CreateUriFromSource(StringUtils.QueryToDictionary(sourceString));
		}

		// Token: 0x06002401 RID: 9217 RVA: 0x000ACD98 File Offset: 0x000AAF98
		private Uri CreateUriFromSource(IDictionary<string, string> sourceParameters)
		{
			string text = "others";
			foreach (KeyValuePair<string, string> keyValuePair in AppSource.SourceMapping)
			{
				if (sourceParameters.ContainsKey(keyValuePair.Key))
				{
					text = keyValuePair.Value;
					break;
				}
			}
			string[] array;
			if (AppSource.SourceFilters.TryGetValue(text, out array))
			{
				foreach (string key in array)
				{
					sourceParameters.Remove(key);
				}
			}
			Uri result = null;
			if (sourceParameters.Count > 0)
			{
				result = new Uri(text + "://?" + StringUtils.DictionaryToQuery(sourceParameters));
			}
			return result;
		}

		// Token: 0x06002402 RID: 9218 RVA: 0x000ACE84 File Offset: 0x000AB084
		public override string ToString()
		{
			if (this.Uri == null)
			{
				return string.Empty;
			}
			return this.Uri.ToString();
		}

		// Token: 0x04001B0D RID: 6925
		public const string LocalNotificationScheme = "local";

		// Token: 0x04001B0E RID: 6926
		public const string PushNotificationScheme = "push";

		// Token: 0x04001B0F RID: 6927
		public const string WidgetScheme = "widget";

		// Token: 0x04001B10 RID: 6928
		public const string FacebookScheme = "facebook";

		// Token: 0x04001B11 RID: 6929
		public const string OthersScheme = "others";

		// Token: 0x04001B12 RID: 6930
		public const string SchemeSeparator = "://";

		// Token: 0x04001B13 RID: 6931
		public const string QuerySeparator = "?";

		// Token: 0x04001B14 RID: 6932
		private const string SourceKeyLocalNotification = "sp_notification";

		// Token: 0x04001B15 RID: 6933
		private const string SourceKeyWidget = "widget";

		// Token: 0x04001B16 RID: 6934
		private const string SourceKeyFacebookLink = "applink_data";

		// Token: 0x04001B17 RID: 6935
		private static readonly List<string> CustomSchemes = new List<string>
		{
			"local",
			"push",
			"widget",
			"facebook",
			"others"
		};

		// Token: 0x04001B18 RID: 6936
		private static readonly Dictionary<string, string> SourceMapping = new Dictionary<string, string>
		{
			{
				"sp_notification",
				"local"
			},
			{
				"widget",
				"widget"
			},
			{
				"applink_data",
				"facebook"
			}
		};

		// Token: 0x04001B19 RID: 6937
		private static readonly Dictionary<string, string[]> SourceFilters = new Dictionary<string, string[]>
		{
			{
				"local",
				new string[0]
			},
			{
				"widget",
				new string[0]
			},
			{
				"facebook",
				new string[0]
			},
			{
				"others",
				new string[]
				{
					"profile"
				}
			}
		};

		// Token: 0x04001B1A RID: 6938
		private Uri _uri;
	}
}
