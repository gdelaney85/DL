using System;
using System.Collections.Generic;

namespace fastJSON
{
	// Token: 0x02000498 RID: 1176
	public static class JSON
	{
		// Token: 0x0600266C RID: 9836 RVA: 0x000B4ACC File Offset: 0x000B2CCC
		public static string ToNiceJSON(object obj, JSONParameters param)
		{
			string input = JSON.ToJSON(obj, param);
			return JSON.Beautify(input);
		}

		// Token: 0x0600266D RID: 9837 RVA: 0x000B4AE8 File Offset: 0x000B2CE8
		public static string ToJSON(object obj)
		{
			return JSON.ToJSON(obj, JSON.Parameters);
		}

		// Token: 0x0600266E RID: 9838 RVA: 0x000B4AF8 File Offset: 0x000B2CF8
		public static string ToJSON(object obj, JSONParameters param)
		{
			param.FixValues();
			Type type = null;
			if (obj == null)
			{
				return "null";
			}
			if (obj.GetType().IsGenericType)
			{
				type = Reflection.Instance.GetGenericTypeDefinition(obj.GetType());
			}
			if (type == typeof(Dictionary<, >) || type == typeof(List<>))
			{
				param.UsingGlobalTypes = false;
			}
			if (param.EnableAnonymousTypes)
			{
				param.UseExtensions = false;
				param.UsingGlobalTypes = false;
			}
			return new JSONSerializer(param).ConvertToJSON(obj);
		}

		// Token: 0x0600266F RID: 9839 RVA: 0x000B4B88 File Offset: 0x000B2D88
		public static object Parse(string json)
		{
			return new JsonParser(json).Decode();
		}

		// Token: 0x06002670 RID: 9840 RVA: 0x000B4B98 File Offset: 0x000B2D98
		public static T ToObject<T>(string json)
		{
			return new deserializer(JSON.Parameters).ToObject<T>(json);
		}

		// Token: 0x06002671 RID: 9841 RVA: 0x000B4BAC File Offset: 0x000B2DAC
		public static T ToObject<T>(string json, JSONParameters param)
		{
			return new deserializer(param).ToObject<T>(json);
		}

		// Token: 0x06002672 RID: 9842 RVA: 0x000B4BBC File Offset: 0x000B2DBC
		public static object ToObject(string json)
		{
			return new deserializer(JSON.Parameters).ToObject(json, null);
		}

		// Token: 0x06002673 RID: 9843 RVA: 0x000B4BD0 File Offset: 0x000B2DD0
		public static object ToObject(string json, JSONParameters param)
		{
			return new deserializer(param).ToObject(json, null);
		}

		// Token: 0x06002674 RID: 9844 RVA: 0x000B4BE0 File Offset: 0x000B2DE0
		public static object ToObject(string json, Type type)
		{
			return new deserializer(JSON.Parameters).ToObject(json, type);
		}

		// Token: 0x06002675 RID: 9845 RVA: 0x000B4BF4 File Offset: 0x000B2DF4
		public static object FillObject(object input, string json)
		{
			Dictionary<string, object> dictionary = new JsonParser(json).Decode() as Dictionary<string, object>;
			if (dictionary == null)
			{
				return null;
			}
			return new deserializer(JSON.Parameters).ParseDictionary(dictionary, null, input.GetType(), input);
		}

		// Token: 0x06002676 RID: 9846 RVA: 0x000B4C34 File Offset: 0x000B2E34
		public static object DeepCopy(object obj)
		{
			return new deserializer(JSON.Parameters).ToObject(JSON.ToJSON(obj));
		}

		// Token: 0x06002677 RID: 9847 RVA: 0x000B4C4C File Offset: 0x000B2E4C
		public static T DeepCopy<T>(T obj)
		{
			return new deserializer(JSON.Parameters).ToObject<T>(JSON.ToJSON(obj));
		}

		// Token: 0x06002678 RID: 9848 RVA: 0x000B4C68 File Offset: 0x000B2E68
		public static string Beautify(string input)
		{
			return Formatter.PrettyPrint(input);
		}

		// Token: 0x06002679 RID: 9849 RVA: 0x000B4C70 File Offset: 0x000B2E70
		public static void RegisterCustomType(Type type, Serialize serializer, Deserialize deserializer)
		{
			Reflection.Instance.RegisterCustomType(type, serializer, deserializer);
		}

		// Token: 0x0600267A RID: 9850 RVA: 0x000B4C80 File Offset: 0x000B2E80
		public static void ClearReflectionCache()
		{
			Reflection.Instance.ClearReflectionCache();
		}

		// Token: 0x0600267B RID: 9851 RVA: 0x000B4C8C File Offset: 0x000B2E8C
		internal static long CreateLong(out long num, string s, int index, int count)
		{
			num = 0L;
			bool flag = false;
			int i = 0;
			while (i < count)
			{
				char c = s[index];
				if (c == '-')
				{
					flag = true;
				}
				else if (c == '+')
				{
					flag = false;
				}
				else
				{
					num *= 10L;
					num += (long)(c - '0');
				}
				i++;
				index++;
			}
			if (flag)
			{
				num = -num;
			}
			return num;
		}

		// Token: 0x04001BD6 RID: 7126
		public static JSONParameters Parameters = new JSONParameters();
	}
}
