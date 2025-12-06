using System;
using System.Collections.Generic;
using Facebook.MiniJSON;

namespace Facebook.Unity
{
	// Token: 0x02000089 RID: 137
	internal class MethodArguments
	{
		// Token: 0x0600059E RID: 1438 RVA: 0x0001E130 File Offset: 0x0001C330
		public MethodArguments() : this(new Dictionary<string, object>())
		{
		}

		// Token: 0x0600059F RID: 1439 RVA: 0x0001E140 File Offset: 0x0001C340
		public MethodArguments(MethodArguments methodArgs) : this(methodArgs.arguments)
		{
		}

		// Token: 0x060005A0 RID: 1440 RVA: 0x0001E150 File Offset: 0x0001C350
		private MethodArguments(IDictionary<string, object> arguments)
		{
			this.arguments = arguments;
		}

		// Token: 0x060005A1 RID: 1441 RVA: 0x0001E16C File Offset: 0x0001C36C
		public void AddPrimative<T>(string argumentName, T value) where T : struct
		{
			this.arguments[argumentName] = value;
		}

		// Token: 0x060005A2 RID: 1442 RVA: 0x0001E180 File Offset: 0x0001C380
		public void AddNullablePrimitive<T>(string argumentName, T? nullable) where T : struct
		{
			if (nullable != null && nullable != null)
			{
				this.arguments[argumentName] = nullable.Value;
			}
		}

		// Token: 0x060005A3 RID: 1443 RVA: 0x0001E1C0 File Offset: 0x0001C3C0
		public void AddString(string argumentName, string value)
		{
			if (!string.IsNullOrEmpty(value))
			{
				this.arguments[argumentName] = value;
			}
		}

		// Token: 0x060005A4 RID: 1444 RVA: 0x0001E1DC File Offset: 0x0001C3DC
		public void AddCommaSeparatedList(string argumentName, IEnumerable<string> value)
		{
			if (value != null)
			{
				this.arguments[argumentName] = value.ToCommaSeparateList();
			}
		}

		// Token: 0x060005A5 RID: 1445 RVA: 0x0001E1F8 File Offset: 0x0001C3F8
		public void AddDictionary(string argumentName, IDictionary<string, object> dict)
		{
			if (dict != null)
			{
				this.arguments[argumentName] = MethodArguments.ToStringDict(dict);
			}
		}

		// Token: 0x060005A6 RID: 1446 RVA: 0x0001E214 File Offset: 0x0001C414
		public void AddList<T>(string argumentName, IEnumerable<T> list)
		{
			if (list != null)
			{
				this.arguments[argumentName] = list;
			}
		}

		// Token: 0x060005A7 RID: 1447 RVA: 0x0001E22C File Offset: 0x0001C42C
		public void AddUri(string argumentName, Uri uri)
		{
			if (uri != null && !string.IsNullOrEmpty(uri.AbsoluteUri))
			{
				this.arguments[argumentName] = uri.ToString();
			}
		}

		// Token: 0x060005A8 RID: 1448 RVA: 0x0001E268 File Offset: 0x0001C468
		public string ToJsonString()
		{
			return Json.Serialize(this.arguments);
		}

		// Token: 0x060005A9 RID: 1449 RVA: 0x0001E278 File Offset: 0x0001C478
		private static Dictionary<string, string> ToStringDict(IDictionary<string, object> dict)
		{
			if (dict == null)
			{
				return null;
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			foreach (KeyValuePair<string, object> keyValuePair in dict)
			{
				dictionary[keyValuePair.Key] = keyValuePair.Value.ToString();
			}
			return dictionary;
		}

		// Token: 0x040005DF RID: 1503
		private IDictionary<string, object> arguments = new Dictionary<string, object>();
	}
}
