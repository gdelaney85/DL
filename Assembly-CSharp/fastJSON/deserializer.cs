using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Runtime.Serialization;

namespace fastJSON
{
	// Token: 0x02000499 RID: 1177
	internal class deserializer
	{
		// Token: 0x0600267C RID: 9852 RVA: 0x000B4CFC File Offset: 0x000B2EFC
		public deserializer(JSONParameters param)
		{
			this._params = param;
		}

		// Token: 0x0600267D RID: 9853 RVA: 0x000B4D24 File Offset: 0x000B2F24
		public T ToObject<T>(string json)
		{
			Type typeFromHandle = typeof(T);
			object obj = this.ToObject(json, typeFromHandle);
			if (!typeFromHandle.IsArray)
			{
				return (T)((object)obj);
			}
			if ((obj as ICollection).Count == 0)
			{
				Type elementType = typeFromHandle.GetElementType();
				object obj2 = Array.CreateInstance(elementType, 0);
				return (T)((object)obj2);
			}
			return (T)((object)obj);
		}

		// Token: 0x0600267E RID: 9854 RVA: 0x000B4D84 File Offset: 0x000B2F84
		public object ToObject(string json)
		{
			return this.ToObject(json, null);
		}

		// Token: 0x0600267F RID: 9855 RVA: 0x000B4D90 File Offset: 0x000B2F90
		public object ToObject(string json, Type type)
		{
			this._params.FixValues();
			Type type2 = null;
			if (type != null && type.IsGenericType)
			{
				type2 = Reflection.Instance.GetGenericTypeDefinition(type);
			}
			if (type2 == typeof(Dictionary<, >) || type2 == typeof(List<>))
			{
				this._params.UsingGlobalTypes = false;
			}
			this._usingglobals = this._params.UsingGlobalTypes;
			object obj = new JsonParser(json).Decode();
			if (obj == null)
			{
				return null;
			}
			if (obj is IDictionary)
			{
				if (type != null && type2 == typeof(Dictionary<, >))
				{
					return this.RootDictionary(obj, type);
				}
				return this.ParseDictionary(obj as Dictionary<string, object>, null, type, null);
			}
			else if (obj is List<object>)
			{
				if (type != null && type2 == typeof(Dictionary<, >))
				{
					return this.RootDictionary(obj, type);
				}
				if (type != null && type2 == typeof(List<>))
				{
					return this.RootList(obj, type);
				}
				if (type == typeof(Hashtable))
				{
					return this.RootHashTable((List<object>)obj);
				}
				return (obj as List<object>).ToArray();
			}
			else
			{
				if (type != null && obj.GetType() != type)
				{
					return this.ChangeType(obj, type);
				}
				return obj;
			}
		}

		// Token: 0x06002680 RID: 9856 RVA: 0x000B4EE0 File Offset: 0x000B30E0
		private object RootHashTable(List<object> o)
		{
			Hashtable hashtable = new Hashtable();
			foreach (object obj in o)
			{
				Dictionary<string, object> dictionary = (Dictionary<string, object>)obj;
				object obj2 = dictionary["k"];
				object obj3 = dictionary["v"];
				if (obj2 is Dictionary<string, object>)
				{
					obj2 = this.ParseDictionary((Dictionary<string, object>)obj2, null, typeof(object), null);
				}
				if (obj3 is Dictionary<string, object>)
				{
					obj3 = this.ParseDictionary((Dictionary<string, object>)obj3, null, typeof(object), null);
				}
				hashtable.Add(obj2, obj3);
			}
			return hashtable;
		}

		// Token: 0x06002681 RID: 9857 RVA: 0x000B4FB4 File Offset: 0x000B31B4
		private object ChangeType(object value, Type conversionType)
		{
			if (conversionType == typeof(int))
			{
				return (int)((long)value);
			}
			if (conversionType == typeof(long))
			{
				return (long)value;
			}
			if (conversionType == typeof(string))
			{
				return (string)value;
			}
			if (conversionType.IsEnum)
			{
				return this.CreateEnum(conversionType, value);
			}
			if (conversionType == typeof(DateTime))
			{
				return this.CreateDateTime((string)value);
			}
			if (Reflection.Instance.IsTypeRegistered(conversionType))
			{
				return Reflection.Instance.CreateCustom((string)value, conversionType);
			}
			if (this.IsNullable(conversionType))
			{
				if (value == null)
				{
					return value;
				}
				conversionType = this.UnderlyingTypeOf(conversionType);
			}
			if (conversionType == typeof(Guid))
			{
				return this.CreateGuid((string)value);
			}
			return Convert.ChangeType(value, conversionType, CultureInfo.InvariantCulture);
		}

		// Token: 0x06002682 RID: 9858 RVA: 0x000B50B4 File Offset: 0x000B32B4
		private bool IsNullable(Type t)
		{
			if (!t.IsGenericType)
			{
				return false;
			}
			Type genericTypeDefinition = t.GetGenericTypeDefinition();
			return genericTypeDefinition.Equals(typeof(Nullable<>));
		}

		// Token: 0x06002683 RID: 9859 RVA: 0x000B50E8 File Offset: 0x000B32E8
		private Type UnderlyingTypeOf(Type t)
		{
			return t.GetGenericArguments()[0];
		}

		// Token: 0x06002684 RID: 9860 RVA: 0x000B50F4 File Offset: 0x000B32F4
		private object RootList(object parse, Type type)
		{
			Type[] genericArguments = Reflection.Instance.GetGenericArguments(type);
			IList list = (IList)Reflection.Instance.FastCreateInstance(type);
			foreach (object obj in ((IList)parse))
			{
				this._usingglobals = false;
				object value;
				if (obj is Dictionary<string, object>)
				{
					value = this.ParseDictionary(obj as Dictionary<string, object>, null, genericArguments[0], null);
				}
				else
				{
					value = this.ChangeType(obj, genericArguments[0]);
				}
				list.Add(value);
			}
			return list;
		}

		// Token: 0x06002685 RID: 9861 RVA: 0x000B51BC File Offset: 0x000B33BC
		private object RootDictionary(object parse, Type type)
		{
			Type[] genericArguments = Reflection.Instance.GetGenericArguments(type);
			Type type2 = null;
			Type type3 = null;
			if (genericArguments != null)
			{
				type2 = genericArguments[0];
				type3 = genericArguments[1];
			}
			if (parse is Dictionary<string, object>)
			{
				IDictionary dictionary = (IDictionary)Reflection.Instance.FastCreateInstance(type);
				foreach (KeyValuePair<string, object> keyValuePair in ((Dictionary<string, object>)parse))
				{
					object key = this.ChangeType(keyValuePair.Key, type2);
					object value;
					if (keyValuePair.Value is Dictionary<string, object>)
					{
						value = this.ParseDictionary(keyValuePair.Value as Dictionary<string, object>, null, type3, null);
					}
					else if (type3.IsArray)
					{
						value = this.CreateArray((List<object>)keyValuePair.Value, type3, type3.GetElementType(), null);
					}
					else if (keyValuePair.Value is IList)
					{
						value = this.CreateGenericList((List<object>)keyValuePair.Value, type3, type2, null);
					}
					else
					{
						value = this.ChangeType(keyValuePair.Value, type3);
					}
					dictionary.Add(key, value);
				}
				return dictionary;
			}
			if (parse is List<object>)
			{
				return this.CreateDictionary(parse as List<object>, type, genericArguments, null);
			}
			return null;
		}

		// Token: 0x06002686 RID: 9862 RVA: 0x000B5328 File Offset: 0x000B3528
		internal object ParseDictionary(Dictionary<string, object> d, Dictionary<string, object> globaltypes, Type type, object input)
		{
			object obj = string.Empty;
			if (type == typeof(NameValueCollection))
			{
				return this.CreateNV(d);
			}
			if (type == typeof(StringDictionary))
			{
				return this.CreateSD(d);
			}
			if (d.TryGetValue("$i", out obj))
			{
				object result = null;
				this._cirrev.TryGetValue((int)((long)obj), out result);
				return result;
			}
			if (d.TryGetValue("$types", out obj))
			{
				this._usingglobals = true;
				globaltypes = new Dictionary<string, object>();
				foreach (KeyValuePair<string, object> keyValuePair in ((Dictionary<string, object>)obj))
				{
					globaltypes.Add((string)keyValuePair.Value, keyValuePair.Key);
				}
			}
			bool flag = d.TryGetValue("$type", out obj);
			if (flag)
			{
				if (this._usingglobals)
				{
					object empty = string.Empty;
					if (globaltypes != null && globaltypes.TryGetValue((string)obj, out empty))
					{
						obj = empty;
					}
				}
				type = Reflection.Instance.GetTypeFromCache((string)obj);
			}
			if (type == null)
			{
				throw new Exception("Cannot determine type");
			}
			string fullName = type.FullName;
			object obj2 = input;
			if (obj2 == null)
			{
				if (this._params.ParametricConstructorOverride)
				{
					obj2 = FormatterServices.GetUninitializedObject(type);
				}
				else
				{
					obj2 = Reflection.Instance.FastCreateInstance(type);
				}
			}
			int num = 0;
			if (!this._circobj.TryGetValue(obj2, out num))
			{
				num = this._circobj.Count + 1;
				this._circobj.Add(obj2, num);
				this._cirrev.Add(num, obj2);
			}
			Dictionary<string, myPropInfo> dictionary = Reflection.Instance.Getproperties(type, fullName, Reflection.Instance.IsTypeRegistered(type));
			foreach (KeyValuePair<string, object> keyValuePair2 in d)
			{
				string key = keyValuePair2.Key;
				object value = keyValuePair2.Value;
				string text = key.ToLower();
				myPropInfo myPropInfo;
				if (text == "$map")
				{
					this.ProcessMap(obj2, dictionary, (Dictionary<string, object>)d[text]);
				}
				else if (dictionary.TryGetValue(text, out myPropInfo))
				{
					if (myPropInfo.CanWrite && value != null)
					{
						object value2 = null;
						switch (myPropInfo.Type)
						{
						case myPropInfoType.Int:
							value2 = (int)((long)value);
							break;
						case myPropInfoType.Long:
							value2 = (long)value;
							break;
						case myPropInfoType.String:
							value2 = (string)value;
							break;
						case myPropInfoType.Bool:
							value2 = (bool)value;
							break;
						case myPropInfoType.DateTime:
							value2 = this.CreateDateTime((string)value);
							break;
						case myPropInfoType.Enum:
							value2 = this.CreateEnum(myPropInfo.pt, value);
							break;
						case myPropInfoType.Guid:
							value2 = this.CreateGuid((string)value);
							break;
						case myPropInfoType.Array:
							if (!myPropInfo.IsValueType)
							{
								value2 = this.CreateArray((List<object>)value, myPropInfo.pt, myPropInfo.bt, globaltypes);
							}
							break;
						case myPropInfoType.ByteArray:
							value2 = Convert.FromBase64String((string)value);
							break;
						case myPropInfoType.Dictionary:
							value2 = this.CreateDictionary((List<object>)value, myPropInfo.pt, myPropInfo.GenericTypes, globaltypes);
							break;
						case myPropInfoType.StringKeyDictionary:
							value2 = this.CreateStringKeyDictionary((Dictionary<string, object>)value, myPropInfo.pt, myPropInfo.GenericTypes, globaltypes);
							break;
						case myPropInfoType.NameValue:
							value2 = this.CreateNV((Dictionary<string, object>)value);
							break;
						case myPropInfoType.StringDictionary:
							value2 = this.CreateSD((Dictionary<string, object>)value);
							break;
						case myPropInfoType.Custom:
							value2 = Reflection.Instance.CreateCustom((string)value, myPropInfo.pt);
							break;
						default:
							if (myPropInfo.IsGenericType && !myPropInfo.IsValueType && value is List<object>)
							{
								value2 = this.CreateGenericList((List<object>)value, myPropInfo.pt, myPropInfo.bt, globaltypes);
							}
							else if ((myPropInfo.IsClass || myPropInfo.IsStruct) && value is Dictionary<string, object>)
							{
								value2 = this.ParseDictionary((Dictionary<string, object>)value, globaltypes, myPropInfo.pt, myPropInfo.getter(obj2));
							}
							else if (value is List<object>)
							{
								value2 = this.CreateArray((List<object>)value, myPropInfo.pt, typeof(object), globaltypes);
							}
							else if (myPropInfo.IsValueType)
							{
								value2 = this.ChangeType(value, myPropInfo.changeType);
							}
							else
							{
								value2 = value;
							}
							break;
						}
						obj2 = myPropInfo.setter(obj2, value2);
					}
				}
			}
			return obj2;
		}

		// Token: 0x06002687 RID: 9863 RVA: 0x000B5894 File Offset: 0x000B3A94
		private StringDictionary CreateSD(Dictionary<string, object> d)
		{
			StringDictionary stringDictionary = new StringDictionary();
			foreach (KeyValuePair<string, object> keyValuePair in d)
			{
				stringDictionary.Add(keyValuePair.Key, (string)keyValuePair.Value);
			}
			return stringDictionary;
		}

		// Token: 0x06002688 RID: 9864 RVA: 0x000B5910 File Offset: 0x000B3B10
		private NameValueCollection CreateNV(Dictionary<string, object> d)
		{
			NameValueCollection nameValueCollection = new NameValueCollection();
			foreach (KeyValuePair<string, object> keyValuePair in d)
			{
				nameValueCollection.Add(keyValuePair.Key, (string)keyValuePair.Value);
			}
			return nameValueCollection;
		}

		// Token: 0x06002689 RID: 9865 RVA: 0x000B598C File Offset: 0x000B3B8C
		private void ProcessMap(object obj, Dictionary<string, myPropInfo> props, Dictionary<string, object> dic)
		{
			foreach (KeyValuePair<string, object> keyValuePair in dic)
			{
				myPropInfo myPropInfo = props[keyValuePair.Key];
				object obj2 = myPropInfo.getter(obj);
				Type type = Type.GetType((string)keyValuePair.Value);
				if (type == typeof(Guid))
				{
					myPropInfo.setter(obj, this.CreateGuid((string)obj2));
				}
			}
		}

		// Token: 0x0600268A RID: 9866 RVA: 0x000B5A48 File Offset: 0x000B3C48
		private int CreateInteger(string s, int index, int count)
		{
			int num = 0;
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
					num *= 10;
					num += (int)(c - '0');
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

		// Token: 0x0600268B RID: 9867 RVA: 0x000B5AAC File Offset: 0x000B3CAC
		private object CreateEnum(Type pt, object v)
		{
			return Enum.Parse(pt, v.ToString(), true);
		}

		// Token: 0x0600268C RID: 9868 RVA: 0x000B5ABC File Offset: 0x000B3CBC
		private Guid CreateGuid(string s)
		{
			if (s.Length > 30)
			{
				return new Guid(s);
			}
			return new Guid(Convert.FromBase64String(s));
		}

		// Token: 0x0600268D RID: 9869 RVA: 0x000B5AE0 File Offset: 0x000B3CE0
		private DateTime CreateDateTime(string value)
		{
			bool flag = false;
			int millisecond = 0;
			int year = this.CreateInteger(value, 0, 4);
			int month = this.CreateInteger(value, 5, 2);
			int day = this.CreateInteger(value, 8, 2);
			int hour = this.CreateInteger(value, 11, 2);
			int minute = this.CreateInteger(value, 14, 2);
			int second = this.CreateInteger(value, 17, 2);
			if (value.Length > 21 && value[19] == '.')
			{
				millisecond = this.CreateInteger(value, 20, 3);
			}
			if (value[value.Length - 1] == 'Z')
			{
				flag = true;
			}
			if (!this._params.UseUTCDateTime && !flag)
			{
				return new DateTime(year, month, day, hour, minute, second, millisecond);
			}
			DateTime dateTime = new DateTime(year, month, day, hour, minute, second, millisecond, DateTimeKind.Utc);
			return dateTime.ToLocalTime();
		}

		// Token: 0x0600268E RID: 9870 RVA: 0x000B5BB4 File Offset: 0x000B3DB4
		private object CreateArray(List<object> data, Type pt, Type bt, Dictionary<string, object> globalTypes)
		{
			Array array = Array.CreateInstance(bt, data.Count);
			for (int i = 0; i < data.Count; i++)
			{
				object obj = data[i];
				if (obj != null)
				{
					if (obj is IDictionary)
					{
						array.SetValue(this.ParseDictionary((Dictionary<string, object>)obj, globalTypes, bt, null), i);
					}
					else if (obj is ICollection)
					{
						array.SetValue(this.CreateArray((List<object>)obj, bt, bt.GetElementType(), globalTypes), i);
					}
					else
					{
						array.SetValue(this.ChangeType(obj, bt), i);
					}
				}
			}
			return array;
		}

		// Token: 0x0600268F RID: 9871 RVA: 0x000B5C5C File Offset: 0x000B3E5C
		private object CreateGenericList(List<object> data, Type pt, Type bt, Dictionary<string, object> globalTypes)
		{
			IList list = (IList)Reflection.Instance.FastCreateInstance(pt);
			foreach (object obj in data)
			{
				if (obj is IDictionary)
				{
					list.Add(this.ParseDictionary((Dictionary<string, object>)obj, globalTypes, bt, null));
				}
				else if (obj is List<object>)
				{
					if (bt.IsGenericType)
					{
						list.Add((List<object>)obj);
					}
					else
					{
						list.Add(((List<object>)obj).ToArray());
					}
				}
				else
				{
					list.Add(this.ChangeType(obj, bt));
				}
			}
			return list;
		}

		// Token: 0x06002690 RID: 9872 RVA: 0x000B5D40 File Offset: 0x000B3F40
		private object CreateStringKeyDictionary(Dictionary<string, object> reader, Type pt, Type[] types, Dictionary<string, object> globalTypes)
		{
			IDictionary dictionary = (IDictionary)Reflection.Instance.FastCreateInstance(pt);
			Type bt = null;
			Type type = null;
			if (types != null)
			{
				bt = types[0];
				type = types[1];
			}
			foreach (KeyValuePair<string, object> keyValuePair in reader)
			{
				string key = keyValuePair.Key;
				object value;
				if (keyValuePair.Value is Dictionary<string, object>)
				{
					value = this.ParseDictionary((Dictionary<string, object>)keyValuePair.Value, globalTypes, type, null);
				}
				else if (types != null && type.IsArray)
				{
					if (keyValuePair.Value is Array)
					{
						value = keyValuePair.Value;
					}
					else
					{
						value = this.CreateArray((List<object>)keyValuePair.Value, type, type.GetElementType(), globalTypes);
					}
				}
				else if (keyValuePair.Value is IList)
				{
					value = this.CreateGenericList((List<object>)keyValuePair.Value, type, bt, globalTypes);
				}
				else
				{
					value = this.ChangeType(keyValuePair.Value, type);
				}
				dictionary.Add(key, value);
			}
			return dictionary;
		}

		// Token: 0x06002691 RID: 9873 RVA: 0x000B5E94 File Offset: 0x000B4094
		private object CreateDictionary(List<object> reader, Type pt, Type[] types, Dictionary<string, object> globalTypes)
		{
			IDictionary dictionary = (IDictionary)Reflection.Instance.FastCreateInstance(pt);
			Type type = null;
			Type type2 = null;
			if (types != null)
			{
				type = types[0];
				type2 = types[1];
			}
			foreach (object obj in reader)
			{
				Dictionary<string, object> dictionary2 = (Dictionary<string, object>)obj;
				object obj2 = dictionary2["k"];
				object obj3 = dictionary2["v"];
				if (obj2 is Dictionary<string, object>)
				{
					obj2 = this.ParseDictionary((Dictionary<string, object>)obj2, globalTypes, type, null);
				}
				else
				{
					obj2 = this.ChangeType(obj2, type);
				}
				if (obj3 is Dictionary<string, object>)
				{
					obj3 = this.ParseDictionary((Dictionary<string, object>)obj3, globalTypes, type2, null);
				}
				else
				{
					obj3 = this.ChangeType(obj3, type2);
				}
				dictionary.Add(obj2, obj3);
			}
			return dictionary;
		}

		// Token: 0x04001BD7 RID: 7127
		private JSONParameters _params;

		// Token: 0x04001BD8 RID: 7128
		private bool _usingglobals;

		// Token: 0x04001BD9 RID: 7129
		private Dictionary<object, int> _circobj = new Dictionary<object, int>();

		// Token: 0x04001BDA RID: 7130
		private Dictionary<int, object> _cirrev = new Dictionary<int, object>();
	}
}
