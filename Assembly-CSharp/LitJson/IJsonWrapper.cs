using System;
using System.Collections;
using System.Collections.Specialized;

namespace LitJson
{
	// Token: 0x0200026C RID: 620
	public interface IJsonWrapper : IEnumerable, IList, IDictionary, ICollection, IOrderedDictionary
	{
		// Token: 0x1700022F RID: 559
		// (get) Token: 0x0600136C RID: 4972
		bool IsArray { get; }

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x0600136D RID: 4973
		bool IsBoolean { get; }

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x0600136E RID: 4974
		bool IsDouble { get; }

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x0600136F RID: 4975
		bool IsInt { get; }

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x06001370 RID: 4976
		bool IsLong { get; }

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x06001371 RID: 4977
		bool IsObject { get; }

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x06001372 RID: 4978
		bool IsString { get; }

		// Token: 0x06001373 RID: 4979
		bool GetBoolean();

		// Token: 0x06001374 RID: 4980
		double GetDouble();

		// Token: 0x06001375 RID: 4981
		int GetInt();

		// Token: 0x06001376 RID: 4982
		JsonType GetJsonType();

		// Token: 0x06001377 RID: 4983
		long GetLong();

		// Token: 0x06001378 RID: 4984
		string GetString();

		// Token: 0x06001379 RID: 4985
		void SetBoolean(bool val);

		// Token: 0x0600137A RID: 4986
		void SetDouble(double val);

		// Token: 0x0600137B RID: 4987
		void SetInt(int val);

		// Token: 0x0600137C RID: 4988
		void SetJsonType(JsonType type);

		// Token: 0x0600137D RID: 4989
		void SetLong(long val);

		// Token: 0x0600137E RID: 4990
		void SetString(string val);

		// Token: 0x0600137F RID: 4991
		string ToJson();

		// Token: 0x06001380 RID: 4992
		void ToJson(JsonWriter writer);
	}
}
