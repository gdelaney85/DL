using System;
using System.Collections;
using System.Collections.Specialized;

namespace LitJson
{
	// Token: 0x02000274 RID: 628
	public class JsonMockWrapper : IEnumerable, IList, IDictionary, ICollection, IOrderedDictionary, IJsonWrapper
	{
		// Token: 0x1700025E RID: 606
		// (get) Token: 0x0600142F RID: 5167 RVA: 0x000487D0 File Offset: 0x000469D0
		bool IList.IsFixedSize
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700025F RID: 607
		// (get) Token: 0x06001430 RID: 5168 RVA: 0x000487D4 File Offset: 0x000469D4
		bool IList.IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000260 RID: 608
		object IList.this[int index]
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x06001433 RID: 5171 RVA: 0x000487E0 File Offset: 0x000469E0
		int IList.Add(object value)
		{
			return 0;
		}

		// Token: 0x06001434 RID: 5172 RVA: 0x000487E4 File Offset: 0x000469E4
		void IList.Clear()
		{
		}

		// Token: 0x06001435 RID: 5173 RVA: 0x000487E8 File Offset: 0x000469E8
		bool IList.Contains(object value)
		{
			return false;
		}

		// Token: 0x06001436 RID: 5174 RVA: 0x000487EC File Offset: 0x000469EC
		int IList.IndexOf(object value)
		{
			return -1;
		}

		// Token: 0x06001437 RID: 5175 RVA: 0x000487F0 File Offset: 0x000469F0
		void IList.Insert(int i, object v)
		{
		}

		// Token: 0x06001438 RID: 5176 RVA: 0x000487F4 File Offset: 0x000469F4
		void IList.Remove(object value)
		{
		}

		// Token: 0x06001439 RID: 5177 RVA: 0x000487F8 File Offset: 0x000469F8
		void IList.RemoveAt(int index)
		{
		}

		// Token: 0x17000261 RID: 609
		// (get) Token: 0x0600143A RID: 5178 RVA: 0x000487FC File Offset: 0x000469FC
		int ICollection.Count
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17000262 RID: 610
		// (get) Token: 0x0600143B RID: 5179 RVA: 0x00048800 File Offset: 0x00046A00
		bool ICollection.IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000263 RID: 611
		// (get) Token: 0x0600143C RID: 5180 RVA: 0x00048804 File Offset: 0x00046A04
		object ICollection.SyncRoot
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600143D RID: 5181 RVA: 0x00048808 File Offset: 0x00046A08
		void ICollection.CopyTo(Array array, int index)
		{
		}

		// Token: 0x0600143E RID: 5182 RVA: 0x0004880C File Offset: 0x00046A0C
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		// Token: 0x17000264 RID: 612
		// (get) Token: 0x0600143F RID: 5183 RVA: 0x00048810 File Offset: 0x00046A10
		bool IDictionary.IsFixedSize
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x06001440 RID: 5184 RVA: 0x00048814 File Offset: 0x00046A14
		bool IDictionary.IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000266 RID: 614
		// (get) Token: 0x06001441 RID: 5185 RVA: 0x00048818 File Offset: 0x00046A18
		ICollection IDictionary.Keys
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000267 RID: 615
		// (get) Token: 0x06001442 RID: 5186 RVA: 0x0004881C File Offset: 0x00046A1C
		ICollection IDictionary.Values
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000268 RID: 616
		object IDictionary.this[object key]
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x06001445 RID: 5189 RVA: 0x00048828 File Offset: 0x00046A28
		void IDictionary.Add(object k, object v)
		{
		}

		// Token: 0x06001446 RID: 5190 RVA: 0x0004882C File Offset: 0x00046A2C
		void IDictionary.Clear()
		{
		}

		// Token: 0x06001447 RID: 5191 RVA: 0x00048830 File Offset: 0x00046A30
		bool IDictionary.Contains(object key)
		{
			return false;
		}

		// Token: 0x06001448 RID: 5192 RVA: 0x00048834 File Offset: 0x00046A34
		void IDictionary.Remove(object key)
		{
		}

		// Token: 0x06001449 RID: 5193 RVA: 0x00048838 File Offset: 0x00046A38
		IDictionaryEnumerator IDictionary.GetEnumerator()
		{
			return null;
		}

		// Token: 0x17000269 RID: 617
		object IOrderedDictionary.this[int idx]
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x0600144C RID: 5196 RVA: 0x00048844 File Offset: 0x00046A44
		IDictionaryEnumerator IOrderedDictionary.GetEnumerator()
		{
			return null;
		}

		// Token: 0x0600144D RID: 5197 RVA: 0x00048848 File Offset: 0x00046A48
		void IOrderedDictionary.Insert(int i, object k, object v)
		{
		}

		// Token: 0x0600144E RID: 5198 RVA: 0x0004884C File Offset: 0x00046A4C
		void IOrderedDictionary.RemoveAt(int i)
		{
		}

		// Token: 0x1700026A RID: 618
		// (get) Token: 0x0600144F RID: 5199 RVA: 0x00048850 File Offset: 0x00046A50
		public bool IsArray
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700026B RID: 619
		// (get) Token: 0x06001450 RID: 5200 RVA: 0x00048854 File Offset: 0x00046A54
		public bool IsBoolean
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700026C RID: 620
		// (get) Token: 0x06001451 RID: 5201 RVA: 0x00048858 File Offset: 0x00046A58
		public bool IsDouble
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x06001452 RID: 5202 RVA: 0x0004885C File Offset: 0x00046A5C
		public bool IsInt
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700026E RID: 622
		// (get) Token: 0x06001453 RID: 5203 RVA: 0x00048860 File Offset: 0x00046A60
		public bool IsLong
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x06001454 RID: 5204 RVA: 0x00048864 File Offset: 0x00046A64
		public bool IsObject
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000270 RID: 624
		// (get) Token: 0x06001455 RID: 5205 RVA: 0x00048868 File Offset: 0x00046A68
		public bool IsString
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06001456 RID: 5206 RVA: 0x0004886C File Offset: 0x00046A6C
		public bool GetBoolean()
		{
			return false;
		}

		// Token: 0x06001457 RID: 5207 RVA: 0x00048870 File Offset: 0x00046A70
		public double GetDouble()
		{
			return 0.0;
		}

		// Token: 0x06001458 RID: 5208 RVA: 0x0004887C File Offset: 0x00046A7C
		public int GetInt()
		{
			return 0;
		}

		// Token: 0x06001459 RID: 5209 RVA: 0x00048880 File Offset: 0x00046A80
		public JsonType GetJsonType()
		{
			return JsonType.None;
		}

		// Token: 0x0600145A RID: 5210 RVA: 0x00048884 File Offset: 0x00046A84
		public long GetLong()
		{
			return 0L;
		}

		// Token: 0x0600145B RID: 5211 RVA: 0x00048888 File Offset: 0x00046A88
		public string GetString()
		{
			return string.Empty;
		}

		// Token: 0x0600145C RID: 5212 RVA: 0x00048890 File Offset: 0x00046A90
		public void SetBoolean(bool val)
		{
		}

		// Token: 0x0600145D RID: 5213 RVA: 0x00048894 File Offset: 0x00046A94
		public void SetDouble(double val)
		{
		}

		// Token: 0x0600145E RID: 5214 RVA: 0x00048898 File Offset: 0x00046A98
		public void SetInt(int val)
		{
		}

		// Token: 0x0600145F RID: 5215 RVA: 0x0004889C File Offset: 0x00046A9C
		public void SetJsonType(JsonType type)
		{
		}

		// Token: 0x06001460 RID: 5216 RVA: 0x000488A0 File Offset: 0x00046AA0
		public void SetLong(long val)
		{
		}

		// Token: 0x06001461 RID: 5217 RVA: 0x000488A4 File Offset: 0x00046AA4
		public void SetString(string val)
		{
		}

		// Token: 0x06001462 RID: 5218 RVA: 0x000488A8 File Offset: 0x00046AA8
		public string ToJson()
		{
			return string.Empty;
		}

		// Token: 0x06001463 RID: 5219 RVA: 0x000488B0 File Offset: 0x00046AB0
		public void ToJson(JsonWriter writer)
		{
		}
	}
}
