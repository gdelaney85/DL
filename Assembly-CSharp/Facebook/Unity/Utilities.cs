using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Facebook.MiniJSON;

namespace Facebook.Unity
{
	// Token: 0x020000C7 RID: 199
	internal static class Utilities
	{
		// Token: 0x06000723 RID: 1827 RVA: 0x000214AC File Offset: 0x0001F6AC
		public static bool TryGetValue<T>(this IDictionary<string, object> dictionary, string key, out T value)
		{
			object obj;
			if (dictionary.TryGetValue(key, out obj) && obj is T)
			{
				value = (T)((object)obj);
				return true;
			}
			value = default(T);
			return false;
		}

		// Token: 0x06000724 RID: 1828 RVA: 0x000214F0 File Offset: 0x0001F6F0
		public static long TotalSeconds(this DateTime dateTime)
		{
			return (long)(dateTime - new DateTime(1970, 1, 1)).TotalSeconds;
		}

		// Token: 0x06000725 RID: 1829 RVA: 0x0002151C File Offset: 0x0001F71C
		public static T GetValueOrDefault<T>(this IDictionary<string, object> dictionary, string key, bool logWarning = true)
		{
			T result;
			if (!dictionary.TryGetValue(key, out result))
			{
				FacebookLogger.Warn("Did not find expected value '{0}' in dictionary", new string[]
				{
					key
				});
			}
			return result;
		}

		// Token: 0x06000726 RID: 1830 RVA: 0x0002154C File Offset: 0x0001F74C
		public static string ToCommaSeparateList(this IEnumerable<string> list)
		{
			if (list == null)
			{
				return string.Empty;
			}
			return string.Join(",", list.ToArray<string>());
		}

		// Token: 0x06000727 RID: 1831 RVA: 0x0002156C File Offset: 0x0001F76C
		public static string AbsoluteUrlOrEmptyString(this Uri uri)
		{
			if (uri == null)
			{
				return string.Empty;
			}
			return uri.AbsoluteUri;
		}

		// Token: 0x06000728 RID: 1832 RVA: 0x00021588 File Offset: 0x0001F788
		public static string GetUserAgent(string productName, string productVersion)
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[]
			{
				productName,
				productVersion
			});
		}

		// Token: 0x06000729 RID: 1833 RVA: 0x000215A8 File Offset: 0x0001F7A8
		public static string ToJson(this IDictionary<string, object> dictionary)
		{
			return Json.Serialize(dictionary);
		}

		// Token: 0x0600072A RID: 1834 RVA: 0x000215B0 File Offset: 0x0001F7B0
		public static void AddAllKVPFrom<T1, T2>(this IDictionary<T1, T2> dest, IDictionary<T1, T2> source)
		{
			foreach (T1 key in source.Keys)
			{
				dest[key] = source[key];
			}
		}

		// Token: 0x0600072B RID: 1835 RVA: 0x0002161C File Offset: 0x0001F81C
		public static AccessToken ParseAccessTokenFromResult(IDictionary<string, object> resultDictionary)
		{
			string valueOrDefault = resultDictionary.GetValueOrDefault(LoginResult.UserIdKey, true);
			string valueOrDefault2 = resultDictionary.GetValueOrDefault(LoginResult.AccessTokenKey, true);
			DateTime expirationTime = Utilities.ParseExpirationDateFromResult(resultDictionary);
			ICollection<string> permissions = Utilities.ParsePermissionFromResult(resultDictionary);
			DateTime? lastRefresh = Utilities.ParseLastRefreshFromResult(resultDictionary);
			return new AccessToken(valueOrDefault2, valueOrDefault, expirationTime, permissions, lastRefresh);
		}

		// Token: 0x0600072C RID: 1836 RVA: 0x00021664 File Offset: 0x0001F864
		private static DateTime ParseExpirationDateFromResult(IDictionary<string, object> resultDictionary)
		{
			DateTime result;
			if (Constants.IsWeb)
			{
				result = DateTime.Now.AddSeconds((double)resultDictionary.GetValueOrDefault(LoginResult.ExpirationTimestampKey, true));
			}
			else
			{
				string valueOrDefault = resultDictionary.GetValueOrDefault(LoginResult.ExpirationTimestampKey, true);
				int num;
				if (int.TryParse(valueOrDefault, out num) && num > 0)
				{
					result = Utilities.FromTimestamp(num);
				}
				else
				{
					result = DateTime.MaxValue;
				}
			}
			return result;
		}

		// Token: 0x0600072D RID: 1837 RVA: 0x000216D0 File Offset: 0x0001F8D0
		private static DateTime? ParseLastRefreshFromResult(IDictionary<string, object> resultDictionary)
		{
			string valueOrDefault = resultDictionary.GetValueOrDefault(LoginResult.ExpirationTimestampKey, true);
			int num;
			if (int.TryParse(valueOrDefault, out num) && num > 0)
			{
				return new DateTime?(Utilities.FromTimestamp(num));
			}
			return null;
		}

		// Token: 0x0600072E RID: 1838 RVA: 0x00021714 File Offset: 0x0001F914
		private static ICollection<string> ParsePermissionFromResult(IDictionary<string, object> resultDictionary)
		{
			string text;
			IEnumerable<object> source;
			if (resultDictionary.TryGetValue(LoginResult.PermissionsKey, out text))
			{
				source = text.Split(new char[]
				{
					','
				});
			}
			else if (!resultDictionary.TryGetValue(LoginResult.PermissionsKey, out source))
			{
				source = new string[0];
				FacebookLogger.Warn("Failed to find parameter '{0}' in login result", new string[]
				{
					LoginResult.PermissionsKey
				});
			}
			return (from permission in source
			select permission.ToString()).ToList<string>();
		}

		// Token: 0x0600072F RID: 1839 RVA: 0x000217A4 File Offset: 0x0001F9A4
		private static DateTime FromTimestamp(int timestamp)
		{
			DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0);
			return dateTime.AddSeconds((double)timestamp);
		}

		// Token: 0x04000642 RID: 1602
		private const string WarningMissingParameter = "Did not find expected value '{0}' in dictionary";
	}
}
