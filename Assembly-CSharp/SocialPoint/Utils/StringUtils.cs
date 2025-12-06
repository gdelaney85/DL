using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace SocialPoint.Utils
{
	// Token: 0x020005B2 RID: 1458
	public class StringUtils
	{
		// Token: 0x06003219 RID: 12825 RVA: 0x000D9550 File Offset: 0x000D7750
		public static string DictToString<T, V>(IEnumerable<KeyValuePair<T, V>> items, string format = "")
		{
			format = ((!string.IsNullOrEmpty(format)) ? format : "{0}='{1}' ");
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < items.Count<KeyValuePair<T, V>>(); i++)
			{
				KeyValuePair<T, V> keyValuePair = items.ElementAt(i);
				stringBuilder.AppendFormat(format, keyValuePair.Key, keyValuePair.Value);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600321A RID: 12826 RVA: 0x000D95C0 File Offset: 0x000D77C0
		public static void InitCapacity(ref string str, int capacity)
		{
			str = string.Empty;
			while (capacity > 0)
			{
				str += " ";
				capacity--;
			}
		}

		// Token: 0x0600321B RID: 12827 RVA: 0x000D95F4 File Offset: 0x000D77F4
		public static string DictionaryToQuery(IDictionary<string, string> parms)
		{
			string text = string.Empty;
			string text2 = string.Empty;
			foreach (KeyValuePair<string, string> keyValuePair in parms)
			{
				string text3 = text;
				text = string.Concat(new object[]
				{
					text3,
					text2,
					keyValuePair.Key,
					'=',
					keyValuePair.Value
				});
				text2 = string.Empty + '&';
			}
			return text;
		}

		// Token: 0x0600321C RID: 12828 RVA: 0x000D96A0 File Offset: 0x000D78A0
		public static Dictionary<string, string> QueryToDictionary(string query)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			if (string.IsNullOrEmpty(query))
			{
				return dictionary;
			}
			string[] array = query.Split(new char[]
			{
				'&'
			});
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split(new char[]
				{
					'='
				});
				if (array2.Length > 1)
				{
					dictionary[Uri.UnescapeDataString(array2[0])] = Uri.UnescapeDataString(array2[1]);
				}
				else if (!string.IsNullOrEmpty(array2[0]))
				{
					dictionary[Uri.UnescapeDataString(array2[0])] = string.Empty;
				}
			}
			return dictionary;
		}

		// Token: 0x0600321D RID: 12829 RVA: 0x000D9740 File Offset: 0x000D7940
		public static string GetIsoTimeStr(DateTime dt)
		{
			return dt.ToString("yyyyMMddTHHmmssZ");
		}

		// Token: 0x0600321E RID: 12830 RVA: 0x000D9750 File Offset: 0x000D7950
		public static string GetIsoTimeStr(string dts)
		{
			DateTime dateTime = DateTime.ParseExact(dts, "yyyyMMdd", null);
			return StringUtils.GetIsoTimeStr(new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, 0, 0, 0));
		}

		// Token: 0x0600321F RID: 12831 RVA: 0x000D978C File Offset: 0x000D798C
		public static string GetJoinedUrlParams(KeyValuePair<string, string>[] parms)
		{
			string text = string.Empty;
			foreach (KeyValuePair<string, string> keyValuePair in parms)
			{
				string text2 = text;
				text = string.Concat(new string[]
				{
					text2,
					"&",
					keyValuePair.Key,
					"=",
					Uri.EscapeDataString(keyValuePair.Value)
				});
			}
			return text;
		}

		// Token: 0x06003220 RID: 12832 RVA: 0x000D9800 File Offset: 0x000D7A00
		public static byte[] GetBytes(string str)
		{
			byte[] array = new byte[str.Length * 2];
			Buffer.BlockCopy(str.ToCharArray(), 0, array, 0, array.Length);
			return array;
		}

		// Token: 0x06003221 RID: 12833 RVA: 0x000D9830 File Offset: 0x000D7A30
		public static string GetString(byte[] bytes)
		{
			char[] array = new char[bytes.Length / 2];
			Buffer.BlockCopy(bytes, 0, array, 0, bytes.Length);
			return new string(array);
		}

		// Token: 0x06003222 RID: 12834 RVA: 0x000D985C File Offset: 0x000D7A5C
		public static bool IsWildcard(string path)
		{
			int num = path.IndexOfAny(new char[]
			{
				'?',
				'*'
			});
			return num != -1;
		}

		// Token: 0x06003223 RID: 12835 RVA: 0x000D9888 File Offset: 0x000D7A88
		public static string Join<T>(IEnumerable<T> objs, string sep = null)
		{
			if (objs == null)
			{
				return string.Empty;
			}
			if (sep == null)
			{
				sep = ", ";
			}
			List<string> list = new List<string>();
			foreach (T t in objs)
			{
				if (t != null)
				{
					list.Add(t.ToString());
				}
			}
			return string.Join(sep, list.ToArray());
		}

		// Token: 0x06003224 RID: 12836 RVA: 0x000D9928 File Offset: 0x000D7B28
		public static bool GlobMatch(string pattern, string value)
		{
			bool flag = pattern.Contains("**");
			if (flag)
			{
				pattern = pattern.Replace("**", '*'.ToString());
			}
			else if (value.Split(new char[]
			{
				Path.DirectorySeparatorChar
			}).Length != pattern.Split(new char[]
			{
				Path.DirectorySeparatorChar
			}).Length)
			{
				return false;
			}
			int num = 0;
			while (pattern.Length != num)
			{
				char c = pattern[num];
				if (c == '*')
				{
					for (int i = value.Length; i >= num; i--)
					{
						if (StringUtils.GlobMatch(pattern.Substring(num + 1), value.Substring(i)))
						{
							return true;
						}
					}
					return false;
				}
				if (c != '?')
				{
					if (value.Length == num || char.ToUpper(pattern[num]) != char.ToUpper(value[num]))
					{
						return false;
					}
				}
				num++;
			}
			return value.Length == num;
		}

		// Token: 0x06003225 RID: 12837 RVA: 0x000D9A40 File Offset: 0x000D7C40
		public static bool StartsWith(string a, string b)
		{
			int length = a.Length;
			int length2 = b.Length;
			int num = 0;
			int num2 = 0;
			while (num < length && num2 < length2 && a[num] == b[num2])
			{
				num++;
				num2++;
			}
			return (num2 == length2 && length >= length2) || (num == length && length2 >= length);
		}

		// Token: 0x06003226 RID: 12838 RVA: 0x000D9AB0 File Offset: 0x000D7CB0
		public static bool EndsWith(string a, string b)
		{
			int num = a.Length - 1;
			int num2 = b.Length - 1;
			while (num >= 0 && num2 >= 0 && a[num] == b[num2])
			{
				num--;
				num2--;
			}
			return (num2 < 0 && a.Length >= b.Length) || (num < 0 && b.Length >= a.Length);
		}

		// Token: 0x040022A9 RID: 8873
		private const char QuerySeparator = '&';

		// Token: 0x040022AA RID: 8874
		private const char QueryAssign = '=';

		// Token: 0x040022AB RID: 8875
		public const char WildcardMultiChar = '*';

		// Token: 0x040022AC RID: 8876
		public const string WildcardDeep = "**";

		// Token: 0x040022AD RID: 8877
		public const char WildcardOneChar = '?';

		// Token: 0x040022AE RID: 8878
		private const string DefaultJoinSeparator = ", ";
	}
}
