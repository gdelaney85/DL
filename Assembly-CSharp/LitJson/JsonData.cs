using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;

namespace LitJson
{
	// Token: 0x0200026D RID: 621
	public class JsonData : IEnumerable, IList, IDictionary, ICollection, IOrderedDictionary, IJsonWrapper, IEquatable<JsonData>
	{
		// Token: 0x06001381 RID: 4993 RVA: 0x00045D2C File Offset: 0x00043F2C
		public JsonData()
		{
		}

		// Token: 0x06001382 RID: 4994 RVA: 0x00045D34 File Offset: 0x00043F34
		public JsonData(bool boolean)
		{
			this.type = JsonType.Boolean;
			this.inst_boolean = boolean;
		}

		// Token: 0x06001383 RID: 4995 RVA: 0x00045D4C File Offset: 0x00043F4C
		public JsonData(double number)
		{
			this.type = JsonType.Double;
			this.inst_double = number;
		}

		// Token: 0x06001384 RID: 4996 RVA: 0x00045D64 File Offset: 0x00043F64
		public JsonData(int number)
		{
			this.type = JsonType.Int;
			this.inst_int = number;
		}

		// Token: 0x06001385 RID: 4997 RVA: 0x00045D7C File Offset: 0x00043F7C
		public JsonData(long number)
		{
			this.type = JsonType.Long;
			this.inst_long = number;
		}

		// Token: 0x06001386 RID: 4998 RVA: 0x00045D94 File Offset: 0x00043F94
		public JsonData(object obj)
		{
			if (obj is bool)
			{
				this.type = JsonType.Boolean;
				this.inst_boolean = (bool)obj;
				return;
			}
			if (obj is double)
			{
				this.type = JsonType.Double;
				this.inst_double = (double)obj;
				return;
			}
			if (obj is int)
			{
				this.type = JsonType.Int;
				this.inst_int = (int)obj;
				return;
			}
			if (obj is long)
			{
				this.type = JsonType.Long;
				this.inst_long = (long)obj;
				return;
			}
			if (obj is string)
			{
				this.type = JsonType.String;
				this.inst_string = (string)obj;
				return;
			}
			throw new ArgumentException("Unable to wrap the given object with JsonData");
		}

		// Token: 0x06001387 RID: 4999 RVA: 0x00045E4C File Offset: 0x0004404C
		public JsonData(string str)
		{
			this.type = JsonType.String;
			this.inst_string = str;
		}

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x06001388 RID: 5000 RVA: 0x00045E64 File Offset: 0x00044064
		int ICollection.Count
		{
			get
			{
				return this.Count;
			}
		}

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x06001389 RID: 5001 RVA: 0x00045E6C File Offset: 0x0004406C
		bool ICollection.IsSynchronized
		{
			get
			{
				return this.EnsureCollection().IsSynchronized;
			}
		}

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x0600138A RID: 5002 RVA: 0x00045E7C File Offset: 0x0004407C
		object ICollection.SyncRoot
		{
			get
			{
				return this.EnsureCollection().SyncRoot;
			}
		}

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x0600138B RID: 5003 RVA: 0x00045E8C File Offset: 0x0004408C
		bool IDictionary.IsFixedSize
		{
			get
			{
				return this.EnsureDictionary().IsFixedSize;
			}
		}

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x0600138C RID: 5004 RVA: 0x00045E9C File Offset: 0x0004409C
		bool IDictionary.IsReadOnly
		{
			get
			{
				return this.EnsureDictionary().IsReadOnly;
			}
		}

		// Token: 0x1700023B RID: 571
		// (get) Token: 0x0600138D RID: 5005 RVA: 0x00045EAC File Offset: 0x000440AC
		ICollection IDictionary.Keys
		{
			get
			{
				this.EnsureDictionary();
				IList<string> list = new List<string>();
				foreach (KeyValuePair<string, JsonData> keyValuePair in this.object_list)
				{
					list.Add(keyValuePair.Key);
				}
				return (ICollection)list;
			}
		}

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x0600138E RID: 5006 RVA: 0x00045F28 File Offset: 0x00044128
		ICollection IDictionary.Values
		{
			get
			{
				this.EnsureDictionary();
				IList<JsonData> list = new List<JsonData>();
				foreach (KeyValuePair<string, JsonData> keyValuePair in this.object_list)
				{
					list.Add(keyValuePair.Value);
				}
				return (ICollection)list;
			}
		}

		// Token: 0x1700023D RID: 573
		// (get) Token: 0x0600138F RID: 5007 RVA: 0x00045FA4 File Offset: 0x000441A4
		bool IJsonWrapper.IsArray
		{
			get
			{
				return this.IsArray;
			}
		}

		// Token: 0x1700023E RID: 574
		// (get) Token: 0x06001390 RID: 5008 RVA: 0x00045FAC File Offset: 0x000441AC
		bool IJsonWrapper.IsBoolean
		{
			get
			{
				return this.IsBoolean;
			}
		}

		// Token: 0x1700023F RID: 575
		// (get) Token: 0x06001391 RID: 5009 RVA: 0x00045FB4 File Offset: 0x000441B4
		bool IJsonWrapper.IsDouble
		{
			get
			{
				return this.IsDouble;
			}
		}

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x06001392 RID: 5010 RVA: 0x00045FBC File Offset: 0x000441BC
		bool IJsonWrapper.IsInt
		{
			get
			{
				return this.IsInt;
			}
		}

		// Token: 0x17000241 RID: 577
		// (get) Token: 0x06001393 RID: 5011 RVA: 0x00045FC4 File Offset: 0x000441C4
		bool IJsonWrapper.IsLong
		{
			get
			{
				return this.IsLong;
			}
		}

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x06001394 RID: 5012 RVA: 0x00045FCC File Offset: 0x000441CC
		bool IJsonWrapper.IsObject
		{
			get
			{
				return this.IsObject;
			}
		}

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x06001395 RID: 5013 RVA: 0x00045FD4 File Offset: 0x000441D4
		bool IJsonWrapper.IsString
		{
			get
			{
				return this.IsString;
			}
		}

		// Token: 0x17000244 RID: 580
		// (get) Token: 0x06001396 RID: 5014 RVA: 0x00045FDC File Offset: 0x000441DC
		bool IList.IsFixedSize
		{
			get
			{
				return this.EnsureList().IsFixedSize;
			}
		}

		// Token: 0x17000245 RID: 581
		// (get) Token: 0x06001397 RID: 5015 RVA: 0x00045FEC File Offset: 0x000441EC
		bool IList.IsReadOnly
		{
			get
			{
				return this.EnsureList().IsReadOnly;
			}
		}

		// Token: 0x17000246 RID: 582
		object IDictionary.this[object key]
		{
			get
			{
				return this.EnsureDictionary()[key];
			}
			set
			{
				if (!(key is string))
				{
					throw new ArgumentException("The key has to be a string");
				}
				JsonData value2 = this.ToJsonData(value);
				this[(string)key] = value2;
			}
		}

		// Token: 0x17000247 RID: 583
		object IOrderedDictionary.this[int idx]
		{
			get
			{
				this.EnsureDictionary();
				return this.object_list[idx].Value;
			}
			set
			{
				this.EnsureDictionary();
				JsonData value2 = this.ToJsonData(value);
				KeyValuePair<string, JsonData> keyValuePair = this.object_list[idx];
				this.inst_object[keyValuePair.Key] = value2;
				KeyValuePair<string, JsonData> value3 = new KeyValuePair<string, JsonData>(keyValuePair.Key, value2);
				this.object_list[idx] = value3;
			}
		}

		// Token: 0x17000248 RID: 584
		object IList.this[int index]
		{
			get
			{
				return this.EnsureList()[index];
			}
			set
			{
				this.EnsureList();
				JsonData value2 = this.ToJsonData(value);
				this[index] = value2;
			}
		}

		// Token: 0x0600139E RID: 5022 RVA: 0x000460F8 File Offset: 0x000442F8
		void ICollection.CopyTo(Array array, int index)
		{
			this.EnsureCollection().CopyTo(array, index);
		}

		// Token: 0x0600139F RID: 5023 RVA: 0x00046108 File Offset: 0x00044308
		void IDictionary.Add(object key, object value)
		{
			JsonData value2 = this.ToJsonData(value);
			this.EnsureDictionary().Add(key, value2);
			KeyValuePair<string, JsonData> item = new KeyValuePair<string, JsonData>((string)key, value2);
			this.object_list.Add(item);
			this.json = null;
		}

		// Token: 0x060013A0 RID: 5024 RVA: 0x0004614C File Offset: 0x0004434C
		void IDictionary.Clear()
		{
			this.EnsureDictionary().Clear();
			this.object_list.Clear();
			this.json = null;
		}

		// Token: 0x060013A1 RID: 5025 RVA: 0x0004616C File Offset: 0x0004436C
		bool IDictionary.Contains(object key)
		{
			return this.EnsureDictionary().Contains(key);
		}

		// Token: 0x060013A2 RID: 5026 RVA: 0x0004617C File Offset: 0x0004437C
		IDictionaryEnumerator IDictionary.GetEnumerator()
		{
			return ((IOrderedDictionary)this).GetEnumerator();
		}

		// Token: 0x060013A3 RID: 5027 RVA: 0x00046184 File Offset: 0x00044384
		void IDictionary.Remove(object key)
		{
			this.EnsureDictionary().Remove(key);
			for (int i = 0; i < this.object_list.Count; i++)
			{
				if (this.object_list[i].Key == (string)key)
				{
					this.object_list.RemoveAt(i);
					break;
				}
			}
			this.json = null;
		}

		// Token: 0x060013A4 RID: 5028 RVA: 0x000461F8 File Offset: 0x000443F8
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.EnsureCollection().GetEnumerator();
		}

		// Token: 0x060013A5 RID: 5029 RVA: 0x00046208 File Offset: 0x00044408
		bool IJsonWrapper.GetBoolean()
		{
			if (this.type != JsonType.Boolean)
			{
				throw new InvalidOperationException("JsonData instance doesn't hold a boolean");
			}
			return this.inst_boolean;
		}

		// Token: 0x060013A6 RID: 5030 RVA: 0x00046228 File Offset: 0x00044428
		double IJsonWrapper.GetDouble()
		{
			if (this.type != JsonType.Double)
			{
				throw new InvalidOperationException("JsonData instance doesn't hold a double");
			}
			return this.inst_double;
		}

		// Token: 0x060013A7 RID: 5031 RVA: 0x00046248 File Offset: 0x00044448
		int IJsonWrapper.GetInt()
		{
			if (this.type != JsonType.Int)
			{
				throw new InvalidOperationException("JsonData instance doesn't hold an int");
			}
			return this.inst_int;
		}

		// Token: 0x060013A8 RID: 5032 RVA: 0x00046268 File Offset: 0x00044468
		long IJsonWrapper.GetLong()
		{
			if (this.type != JsonType.Long)
			{
				throw new InvalidOperationException("JsonData instance doesn't hold a long");
			}
			return this.inst_long;
		}

		// Token: 0x060013A9 RID: 5033 RVA: 0x00046288 File Offset: 0x00044488
		string IJsonWrapper.GetString()
		{
			if (this.type != JsonType.String)
			{
				throw new InvalidOperationException("JsonData instance doesn't hold a string");
			}
			return this.inst_string;
		}

		// Token: 0x060013AA RID: 5034 RVA: 0x000462A8 File Offset: 0x000444A8
		void IJsonWrapper.SetBoolean(bool val)
		{
			this.type = JsonType.Boolean;
			this.inst_boolean = val;
			this.json = null;
		}

		// Token: 0x060013AB RID: 5035 RVA: 0x000462C0 File Offset: 0x000444C0
		void IJsonWrapper.SetDouble(double val)
		{
			this.type = JsonType.Double;
			this.inst_double = val;
			this.json = null;
		}

		// Token: 0x060013AC RID: 5036 RVA: 0x000462D8 File Offset: 0x000444D8
		void IJsonWrapper.SetInt(int val)
		{
			this.type = JsonType.Int;
			this.inst_int = val;
			this.json = null;
		}

		// Token: 0x060013AD RID: 5037 RVA: 0x000462F0 File Offset: 0x000444F0
		void IJsonWrapper.SetLong(long val)
		{
			this.type = JsonType.Long;
			this.inst_long = val;
			this.json = null;
		}

		// Token: 0x060013AE RID: 5038 RVA: 0x00046308 File Offset: 0x00044508
		void IJsonWrapper.SetString(string val)
		{
			this.type = JsonType.String;
			this.inst_string = val;
			this.json = null;
		}

		// Token: 0x060013AF RID: 5039 RVA: 0x00046320 File Offset: 0x00044520
		string IJsonWrapper.ToJson()
		{
			return this.ToJson();
		}

		// Token: 0x060013B0 RID: 5040 RVA: 0x00046328 File Offset: 0x00044528
		void IJsonWrapper.ToJson(JsonWriter writer)
		{
			this.ToJson(writer);
		}

		// Token: 0x060013B1 RID: 5041 RVA: 0x00046334 File Offset: 0x00044534
		int IList.Add(object value)
		{
			return this.Add(value);
		}

		// Token: 0x060013B2 RID: 5042 RVA: 0x00046340 File Offset: 0x00044540
		void IList.Clear()
		{
			this.EnsureList().Clear();
			this.json = null;
		}

		// Token: 0x060013B3 RID: 5043 RVA: 0x00046354 File Offset: 0x00044554
		bool IList.Contains(object value)
		{
			return this.EnsureList().Contains(value);
		}

		// Token: 0x060013B4 RID: 5044 RVA: 0x00046364 File Offset: 0x00044564
		int IList.IndexOf(object value)
		{
			return this.EnsureList().IndexOf(value);
		}

		// Token: 0x060013B5 RID: 5045 RVA: 0x00046374 File Offset: 0x00044574
		void IList.Insert(int index, object value)
		{
			this.EnsureList().Insert(index, value);
			this.json = null;
		}

		// Token: 0x060013B6 RID: 5046 RVA: 0x0004638C File Offset: 0x0004458C
		void IList.Remove(object value)
		{
			this.EnsureList().Remove(value);
			this.json = null;
		}

		// Token: 0x060013B7 RID: 5047 RVA: 0x000463A4 File Offset: 0x000445A4
		void IList.RemoveAt(int index)
		{
			this.EnsureList().RemoveAt(index);
			this.json = null;
		}

		// Token: 0x060013B8 RID: 5048 RVA: 0x000463BC File Offset: 0x000445BC
		IDictionaryEnumerator IOrderedDictionary.GetEnumerator()
		{
			this.EnsureDictionary();
			return new OrderedDictionaryEnumerator(this.object_list.GetEnumerator());
		}

		// Token: 0x060013B9 RID: 5049 RVA: 0x000463D8 File Offset: 0x000445D8
		void IOrderedDictionary.Insert(int idx, object key, object value)
		{
			string text = (string)key;
			JsonData value2 = this.ToJsonData(value);
			this[text] = value2;
			KeyValuePair<string, JsonData> item = new KeyValuePair<string, JsonData>(text, value2);
			this.object_list.Insert(idx, item);
		}

		// Token: 0x060013BA RID: 5050 RVA: 0x00046414 File Offset: 0x00044614
		void IOrderedDictionary.RemoveAt(int idx)
		{
			this.EnsureDictionary();
			this.inst_object.Remove(this.object_list[idx].Key);
			this.object_list.RemoveAt(idx);
		}

		// Token: 0x17000249 RID: 585
		// (get) Token: 0x060013BB RID: 5051 RVA: 0x00046454 File Offset: 0x00044654
		public int Count
		{
			get
			{
				return this.EnsureCollection().Count;
			}
		}

		// Token: 0x1700024A RID: 586
		// (get) Token: 0x060013BC RID: 5052 RVA: 0x00046464 File Offset: 0x00044664
		public bool IsArray
		{
			get
			{
				return this.type == JsonType.Array;
			}
		}

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x060013BD RID: 5053 RVA: 0x00046470 File Offset: 0x00044670
		public bool IsBoolean
		{
			get
			{
				return this.type == JsonType.Boolean;
			}
		}

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x060013BE RID: 5054 RVA: 0x0004647C File Offset: 0x0004467C
		public bool IsDouble
		{
			get
			{
				return this.type == JsonType.Double;
			}
		}

		// Token: 0x1700024D RID: 589
		// (get) Token: 0x060013BF RID: 5055 RVA: 0x00046488 File Offset: 0x00044688
		public bool IsInt
		{
			get
			{
				return this.type == JsonType.Int;
			}
		}

		// Token: 0x1700024E RID: 590
		// (get) Token: 0x060013C0 RID: 5056 RVA: 0x00046494 File Offset: 0x00044694
		public bool IsLong
		{
			get
			{
				return this.type == JsonType.Long;
			}
		}

		// Token: 0x1700024F RID: 591
		// (get) Token: 0x060013C1 RID: 5057 RVA: 0x000464A0 File Offset: 0x000446A0
		public bool IsObject
		{
			get
			{
				return this.type == JsonType.Object;
			}
		}

		// Token: 0x17000250 RID: 592
		// (get) Token: 0x060013C2 RID: 5058 RVA: 0x000464AC File Offset: 0x000446AC
		public bool IsString
		{
			get
			{
				return this.type == JsonType.String;
			}
		}

		// Token: 0x17000251 RID: 593
		// (get) Token: 0x060013C3 RID: 5059 RVA: 0x000464B8 File Offset: 0x000446B8
		public ICollection<string> Keys
		{
			get
			{
				this.EnsureDictionary();
				return this.inst_object.Keys;
			}
		}

		// Token: 0x17000252 RID: 594
		public JsonData this[string prop_name]
		{
			get
			{
				this.EnsureDictionary();
				return this.inst_object[prop_name];
			}
			set
			{
				this.EnsureDictionary();
				KeyValuePair<string, JsonData> keyValuePair = new KeyValuePair<string, JsonData>(prop_name, value);
				if (this.inst_object.ContainsKey(prop_name))
				{
					for (int i = 0; i < this.object_list.Count; i++)
					{
						if (this.object_list[i].Key == prop_name)
						{
							this.object_list[i] = keyValuePair;
							break;
						}
					}
				}
				else
				{
					this.object_list.Add(keyValuePair);
				}
				this.inst_object[prop_name] = value;
				this.json = null;
			}
		}

		// Token: 0x17000253 RID: 595
		public JsonData this[int index]
		{
			get
			{
				this.EnsureCollection();
				if (this.type == JsonType.Array)
				{
					return this.inst_array[index];
				}
				return this.object_list[index].Value;
			}
			set
			{
				this.EnsureCollection();
				if (this.type == JsonType.Array)
				{
					this.inst_array[index] = value;
				}
				else
				{
					KeyValuePair<string, JsonData> keyValuePair = this.object_list[index];
					KeyValuePair<string, JsonData> value2 = new KeyValuePair<string, JsonData>(keyValuePair.Key, value);
					this.object_list[index] = value2;
					this.inst_object[keyValuePair.Key] = value;
				}
				this.json = null;
			}
		}

		// Token: 0x060013C8 RID: 5064 RVA: 0x00046640 File Offset: 0x00044840
		private ICollection EnsureCollection()
		{
			if (this.type == JsonType.Array)
			{
				return (ICollection)this.inst_array;
			}
			if (this.type == JsonType.Object)
			{
				return (ICollection)this.inst_object;
			}
			throw new InvalidOperationException("The JsonData instance has to be initialized first");
		}

		// Token: 0x060013C9 RID: 5065 RVA: 0x00046688 File Offset: 0x00044888
		private IDictionary EnsureDictionary()
		{
			if (this.type == JsonType.Object)
			{
				return (IDictionary)this.inst_object;
			}
			if (this.type != JsonType.None)
			{
				throw new InvalidOperationException("Instance of JsonData is not a dictionary");
			}
			this.type = JsonType.Object;
			this.inst_object = new Dictionary<string, JsonData>();
			this.object_list = new List<KeyValuePair<string, JsonData>>();
			return (IDictionary)this.inst_object;
		}

		// Token: 0x060013CA RID: 5066 RVA: 0x000466EC File Offset: 0x000448EC
		private IList EnsureList()
		{
			if (this.type == JsonType.Array)
			{
				return (IList)this.inst_array;
			}
			if (this.type != JsonType.None)
			{
				throw new InvalidOperationException("Instance of JsonData is not a list");
			}
			this.type = JsonType.Array;
			this.inst_array = new List<JsonData>();
			return (IList)this.inst_array;
		}

		// Token: 0x060013CB RID: 5067 RVA: 0x00046744 File Offset: 0x00044944
		private JsonData ToJsonData(object obj)
		{
			if (obj == null)
			{
				return null;
			}
			if (obj is JsonData)
			{
				return (JsonData)obj;
			}
			return new JsonData(obj);
		}

		// Token: 0x060013CC RID: 5068 RVA: 0x00046774 File Offset: 0x00044974
		private static void WriteJson(IJsonWrapper obj, JsonWriter writer)
		{
			if (obj == null)
			{
				writer.Write(null);
				return;
			}
			if (obj.IsString)
			{
				writer.Write(obj.GetString());
				return;
			}
			if (obj.IsBoolean)
			{
				writer.Write(obj.GetBoolean());
				return;
			}
			if (obj.IsDouble)
			{
				writer.Write(obj.GetDouble());
				return;
			}
			if (obj.IsInt)
			{
				writer.Write(obj.GetInt());
				return;
			}
			if (obj.IsLong)
			{
				writer.Write(obj.GetLong());
				return;
			}
			if (obj.IsArray)
			{
				writer.WriteArrayStart();
				foreach (object obj2 in obj)
				{
					JsonData.WriteJson((JsonData)obj2, writer);
				}
				writer.WriteArrayEnd();
				return;
			}
			if (obj.IsObject)
			{
				writer.WriteObjectStart();
				foreach (object obj3 in obj)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj3;
					writer.WritePropertyName((string)dictionaryEntry.Key);
					JsonData.WriteJson((JsonData)dictionaryEntry.Value, writer);
				}
				writer.WriteObjectEnd();
				return;
			}
		}

		// Token: 0x060013CD RID: 5069 RVA: 0x00046910 File Offset: 0x00044B10
		public int Add(object value)
		{
			JsonData value2 = this.ToJsonData(value);
			this.json = null;
			return this.EnsureList().Add(value2);
		}

		// Token: 0x060013CE RID: 5070 RVA: 0x00046938 File Offset: 0x00044B38
		public void Clear()
		{
			if (this.IsObject)
			{
				((IDictionary)this).Clear();
				return;
			}
			if (this.IsArray)
			{
				((IList)this).Clear();
				return;
			}
		}

		// Token: 0x060013CF RID: 5071 RVA: 0x0004696C File Offset: 0x00044B6C
		public bool Equals(JsonData x)
		{
			if (x == null)
			{
				return false;
			}
			if (x.type != this.type)
			{
				return false;
			}
			switch (this.type)
			{
			case JsonType.None:
				return true;
			case JsonType.Object:
				return this.inst_object.Equals(x.inst_object);
			case JsonType.Array:
				return this.inst_array.Equals(x.inst_array);
			case JsonType.String:
				return this.inst_string.Equals(x.inst_string);
			case JsonType.Int:
				return this.inst_int.Equals(x.inst_int);
			case JsonType.Long:
				return this.inst_long.Equals(x.inst_long);
			case JsonType.Double:
				return this.inst_double.Equals(x.inst_double);
			case JsonType.Boolean:
				return this.inst_boolean.Equals(x.inst_boolean);
			default:
				return false;
			}
		}

		// Token: 0x060013D0 RID: 5072 RVA: 0x00046A48 File Offset: 0x00044C48
		public JsonType GetJsonType()
		{
			return this.type;
		}

		// Token: 0x060013D1 RID: 5073 RVA: 0x00046A50 File Offset: 0x00044C50
		public void SetJsonType(JsonType type)
		{
			if (this.type == type)
			{
				return;
			}
			switch (type)
			{
			case JsonType.Object:
				this.inst_object = new Dictionary<string, JsonData>();
				this.object_list = new List<KeyValuePair<string, JsonData>>();
				break;
			case JsonType.Array:
				this.inst_array = new List<JsonData>();
				break;
			case JsonType.String:
				this.inst_string = null;
				break;
			case JsonType.Int:
				this.inst_int = 0;
				break;
			case JsonType.Long:
				this.inst_long = 0L;
				break;
			case JsonType.Double:
				this.inst_double = 0.0;
				break;
			case JsonType.Boolean:
				this.inst_boolean = false;
				break;
			}
			this.type = type;
		}

		// Token: 0x060013D2 RID: 5074 RVA: 0x00046B14 File Offset: 0x00044D14
		public string ToJson()
		{
			if (this.json != null)
			{
				return this.json;
			}
			StringWriter stringWriter = new StringWriter();
			JsonData.WriteJson(this, new JsonWriter(stringWriter)
			{
				Validate = false
			});
			this.json = stringWriter.ToString();
			return this.json;
		}

		// Token: 0x060013D3 RID: 5075 RVA: 0x00046B60 File Offset: 0x00044D60
		public void ToJson(JsonWriter writer)
		{
			bool validate = writer.Validate;
			writer.Validate = false;
			JsonData.WriteJson(this, writer);
			writer.Validate = validate;
		}

		// Token: 0x060013D4 RID: 5076 RVA: 0x00046B8C File Offset: 0x00044D8C
		public override string ToString()
		{
			switch (this.type)
			{
			case JsonType.Object:
				return "JsonData object";
			case JsonType.Array:
				return "JsonData array";
			case JsonType.String:
				return this.inst_string;
			case JsonType.Int:
				return this.inst_int.ToString();
			case JsonType.Long:
				return this.inst_long.ToString();
			case JsonType.Double:
				return this.inst_double.ToString();
			case JsonType.Boolean:
				return this.inst_boolean.ToString();
			default:
				return "Uninitialized JsonData";
			}
		}

		// Token: 0x060013D5 RID: 5077 RVA: 0x00046C14 File Offset: 0x00044E14
		public static implicit operator JsonData(bool data)
		{
			return new JsonData(data);
		}

		// Token: 0x060013D6 RID: 5078 RVA: 0x00046C1C File Offset: 0x00044E1C
		public static implicit operator JsonData(double data)
		{
			return new JsonData(data);
		}

		// Token: 0x060013D7 RID: 5079 RVA: 0x00046C24 File Offset: 0x00044E24
		public static implicit operator JsonData(int data)
		{
			return new JsonData(data);
		}

		// Token: 0x060013D8 RID: 5080 RVA: 0x00046C2C File Offset: 0x00044E2C
		public static implicit operator JsonData(long data)
		{
			return new JsonData(data);
		}

		// Token: 0x060013D9 RID: 5081 RVA: 0x00046C34 File Offset: 0x00044E34
		public static implicit operator JsonData(string data)
		{
			return new JsonData(data);
		}

		// Token: 0x060013DA RID: 5082 RVA: 0x00046C3C File Offset: 0x00044E3C
		public static explicit operator bool(JsonData data)
		{
			if (data.type != JsonType.Boolean)
			{
				throw new InvalidCastException("Instance of JsonData doesn't hold a double");
			}
			return data.inst_boolean;
		}

		// Token: 0x060013DB RID: 5083 RVA: 0x00046C5C File Offset: 0x00044E5C
		public static explicit operator double(JsonData data)
		{
			if (data.type != JsonType.Double)
			{
				throw new InvalidCastException("Instance of JsonData doesn't hold a double");
			}
			return data.inst_double;
		}

		// Token: 0x060013DC RID: 5084 RVA: 0x00046C7C File Offset: 0x00044E7C
		public static explicit operator int(JsonData data)
		{
			if (data.type != JsonType.Int)
			{
				throw new InvalidCastException("Instance of JsonData doesn't hold an int");
			}
			return data.inst_int;
		}

		// Token: 0x060013DD RID: 5085 RVA: 0x00046C9C File Offset: 0x00044E9C
		public static explicit operator long(JsonData data)
		{
			if (data.type != JsonType.Long)
			{
				throw new InvalidCastException("Instance of JsonData doesn't hold an int");
			}
			return data.inst_long;
		}

		// Token: 0x060013DE RID: 5086 RVA: 0x00046CBC File Offset: 0x00044EBC
		public static explicit operator string(JsonData data)
		{
			if (data.type != JsonType.String)
			{
				throw new InvalidCastException("Instance of JsonData doesn't hold a string");
			}
			return data.inst_string;
		}

		// Token: 0x04000DEA RID: 3562
		private IList<JsonData> inst_array;

		// Token: 0x04000DEB RID: 3563
		private bool inst_boolean;

		// Token: 0x04000DEC RID: 3564
		private double inst_double;

		// Token: 0x04000DED RID: 3565
		private int inst_int;

		// Token: 0x04000DEE RID: 3566
		private long inst_long;

		// Token: 0x04000DEF RID: 3567
		private IDictionary<string, JsonData> inst_object;

		// Token: 0x04000DF0 RID: 3568
		private string inst_string;

		// Token: 0x04000DF1 RID: 3569
		private string json;

		// Token: 0x04000DF2 RID: 3570
		private JsonType type;

		// Token: 0x04000DF3 RID: 3571
		private IList<KeyValuePair<string, JsonData>> object_list;
	}
}
