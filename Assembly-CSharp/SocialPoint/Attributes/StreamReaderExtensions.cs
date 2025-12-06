using System;

namespace SocialPoint.Attributes
{
	// Token: 0x02000489 RID: 1161
	public static class StreamReaderExtensions
	{
		// Token: 0x06002627 RID: 9767 RVA: 0x000B33A0 File Offset: 0x000B15A0
		public static void SkipElement(this IStreamReader reader)
		{
			int num = 0;
			do
			{
				StreamToken token = reader.Token;
				if (token == StreamToken.ArrayStart || token == StreamToken.ObjectStart)
				{
					num++;
				}
				else if (token == StreamToken.ArrayEnd || token == StreamToken.ObjectEnd)
				{
					num--;
				}
				if (num <= 0)
				{
					break;
				}
			}
			while (reader.Read());
		}

		// Token: 0x06002628 RID: 9768 RVA: 0x000B33F8 File Offset: 0x000B15F8
		public static void SkipToObjectEnd(this IStreamReader reader)
		{
			while (reader.Read() && reader.Token != StreamToken.ObjectEnd)
			{
				reader.SkipElement();
			}
		}

		// Token: 0x06002629 RID: 9769 RVA: 0x000B3428 File Offset: 0x000B1628
		public static int GetIntValue(this IStreamReader reader, int defaultValue = 0)
		{
			object value = reader.Value;
			if (reader.Token == StreamToken.Int)
			{
				return (int)value;
			}
			if (value == null || reader.Token == StreamToken.Null)
			{
				return defaultValue;
			}
			int result;
			if (int.TryParse(value.ToString(), out result))
			{
				return result;
			}
			return defaultValue;
		}

		// Token: 0x0600262A RID: 9770 RVA: 0x000B347C File Offset: 0x000B167C
		public static double GetDoubleValue(this IStreamReader reader, double defaultValue = 0.0)
		{
			object value = reader.Value;
			if (reader.Token == StreamToken.Double)
			{
				return (double)value;
			}
			if (value == null || reader.Token == StreamToken.Null)
			{
				return defaultValue;
			}
			double result;
			if (double.TryParse(value.ToString(), out result))
			{
				return result;
			}
			return defaultValue;
		}

		// Token: 0x0600262B RID: 9771 RVA: 0x000B34D0 File Offset: 0x000B16D0
		public static long GetLongValue(this IStreamReader reader, long defaultValue = 0L)
		{
			object value = reader.Value;
			if (reader.Token == StreamToken.Long)
			{
				return (long)value;
			}
			if (value == null || reader.Token == StreamToken.Null)
			{
				return defaultValue;
			}
			long result;
			if (long.TryParse(value.ToString(), out result))
			{
				return result;
			}
			return defaultValue;
		}

		// Token: 0x0600262C RID: 9772 RVA: 0x000B3524 File Offset: 0x000B1724
		public static float GetFloatValue(this IStreamReader reader, float defaultValue = 0f)
		{
			object value = reader.Value;
			if (reader.Token == StreamToken.Long)
			{
				return (float)((long)value);
			}
			if (value == null || reader.Token == StreamToken.Null)
			{
				return defaultValue;
			}
			float result;
			if (float.TryParse(value.ToString(), out result))
			{
				return result;
			}
			return defaultValue;
		}

		// Token: 0x0600262D RID: 9773 RVA: 0x000B3578 File Offset: 0x000B1778
		public static bool GetBoolValue(this IStreamReader reader)
		{
			return reader.Token == StreamToken.Boolean && (bool)reader.Value;
		}

		// Token: 0x0600262E RID: 9774 RVA: 0x000B3594 File Offset: 0x000B1794
		public static string GetStringValue(this IStreamReader reader)
		{
			object value = reader.Value;
			if (value != null)
			{
				return value.ToString();
			}
			return string.Empty;
		}

		// Token: 0x0600262F RID: 9775 RVA: 0x000B35BC File Offset: 0x000B17BC
		private static AttrDic ParseObject(this IStreamReader reader)
		{
			AttrDic attrDic = new AttrDic(null);
			while (reader.Read())
			{
				if (reader.Token == StreamToken.ObjectEnd)
				{
					break;
				}
				if (reader.Token != StreamToken.PropertyName)
				{
					throw new InvalidOperationException("Trying to parse object without property name.");
				}
				string key = (string)reader.Value;
				reader.Read();
				attrDic.Set(key, reader.ParseElement());
			}
			return attrDic;
		}

		// Token: 0x06002630 RID: 9776 RVA: 0x000B362C File Offset: 0x000B182C
		private static AttrList ParseArray(this IStreamReader reader)
		{
			AttrList attrList = new AttrList(null);
			while (reader.Read())
			{
				if (reader.Token == StreamToken.ArrayEnd)
				{
					break;
				}
				attrList.Add(reader.ParseElement());
			}
			return attrList;
		}

		// Token: 0x06002631 RID: 9777 RVA: 0x000B3670 File Offset: 0x000B1870
		private static Attr ParseValue(this IStreamReader reader)
		{
			if (reader.Token == StreamToken.Boolean)
			{
				return new AttrBool((bool)reader.Value);
			}
			if (reader.Token == StreamToken.Int)
			{
				return new AttrInt((int)reader.Value);
			}
			if (reader.Token == StreamToken.Long)
			{
				return new AttrLong((long)reader.Value);
			}
			if (reader.Token == StreamToken.Double)
			{
				return new AttrDouble((double)reader.Value);
			}
			if (reader.Token == StreamToken.String)
			{
				return new AttrString((string)reader.Value);
			}
			if (reader.Token == StreamToken.Null)
			{
				return new AttrEmpty();
			}
			throw new InvalidOperationException("Unsupported attr value.");
		}

		// Token: 0x06002632 RID: 9778 RVA: 0x000B3730 File Offset: 0x000B1930
		public static Attr ParseElement(this IStreamReader reader)
		{
			if (reader.Token == StreamToken.ObjectStart)
			{
				return reader.ParseObject();
			}
			if (reader.Token == StreamToken.ArrayStart)
			{
				return reader.ParseArray();
			}
			if (reader.Token == StreamToken.None)
			{
				return null;
			}
			return reader.ParseValue();
		}
	}
}
