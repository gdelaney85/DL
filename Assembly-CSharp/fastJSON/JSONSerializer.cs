using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Text;

namespace fastJSON
{
	// Token: 0x0200049C RID: 1180
	internal sealed class JSONSerializer
	{
		// Token: 0x060026A5 RID: 9893 RVA: 0x000B6ADC File Offset: 0x000B4CDC
		internal JSONSerializer(JSONParameters param)
		{
			this._params = param;
			this._useEscapedUnicode = this._params.UseEscapedUnicode;
			this._MAX_DEPTH = (int)this._params.SerializerMaxDepth;
		}

		// Token: 0x060026A6 RID: 9894 RVA: 0x000B6B44 File Offset: 0x000B4D44
		internal string ConvertToJSON(object obj)
		{
			this.WriteValue(obj);
			if (this._params.UsingGlobalTypes && this._globalTypes != null && this._globalTypes.Count > 0)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("\"$types\":{");
				bool flag = false;
				foreach (KeyValuePair<string, int> keyValuePair in this._globalTypes)
				{
					if (flag)
					{
						stringBuilder.Append(',');
					}
					flag = true;
					stringBuilder.Append('"');
					stringBuilder.Append(keyValuePair.Key);
					stringBuilder.Append("\":\"");
					stringBuilder.Append(keyValuePair.Value);
					stringBuilder.Append('"');
				}
				stringBuilder.Append("},");
				this._output.Insert(this._before, stringBuilder.ToString());
			}
			return this._output.ToString();
		}

		// Token: 0x060026A7 RID: 9895 RVA: 0x000B6C64 File Offset: 0x000B4E64
		private void WriteValue(object obj)
		{
			if (obj == null || obj is DBNull)
			{
				this._output.Append("null");
			}
			else if (obj is string || obj is char)
			{
				this.WriteString(obj.ToString());
			}
			else if (obj is Guid)
			{
				this.WriteGuid((Guid)obj);
			}
			else if (obj is bool)
			{
				this._output.Append((!(bool)obj) ? "false" : "true");
			}
			else if (obj is int || obj is long || obj is double || obj is decimal || obj is float || obj is byte || obj is short || obj is sbyte || obj is ushort || obj is uint || obj is ulong)
			{
				this._output.Append(((IConvertible)obj).ToString(NumberFormatInfo.InvariantInfo));
			}
			else if (obj is DateTime)
			{
				this.WriteDateTime((DateTime)obj);
			}
			else if (!this._params.KVStyleStringDictionary && obj is IDictionary && obj.GetType().IsGenericType && obj.GetType().GetGenericArguments()[0] == typeof(string))
			{
				this.WriteStringDictionary((IDictionary)obj);
			}
			else if (obj is IDictionary)
			{
				this.WriteDictionary((IDictionary)obj);
			}
			else if (obj is byte[])
			{
				this.WriteBytes((byte[])obj);
			}
			else if (obj is StringDictionary)
			{
				this.WriteSD((StringDictionary)obj);
			}
			else if (obj is NameValueCollection)
			{
				this.WriteNV((NameValueCollection)obj);
			}
			else if (obj is IEnumerable)
			{
				this.WriteArray((IEnumerable)obj);
			}
			else if (obj is Enum)
			{
				this.WriteEnum((Enum)obj);
			}
			else if (Reflection.Instance.IsTypeRegistered(obj.GetType()))
			{
				this.WriteCustom(obj);
			}
			else
			{
				this.WriteObject(obj);
			}
		}

		// Token: 0x060026A8 RID: 9896 RVA: 0x000B6EF0 File Offset: 0x000B50F0
		private void WriteNV(NameValueCollection nameValueCollection)
		{
			this._output.Append('{');
			bool flag = false;
			foreach (object obj in nameValueCollection)
			{
				string text = (string)obj;
				if (this._params.SerializeNullValues || nameValueCollection[text] != null)
				{
					if (flag)
					{
						this._output.Append(',');
					}
					if (this._params.SerializeToLowerCaseNames)
					{
						this.WritePair(text.ToLower(), nameValueCollection[text]);
					}
					else
					{
						this.WritePair(text, nameValueCollection[text]);
					}
					flag = true;
				}
			}
			this._output.Append('}');
		}

		// Token: 0x060026A9 RID: 9897 RVA: 0x000B6FE0 File Offset: 0x000B51E0
		private void WriteSD(StringDictionary stringDictionary)
		{
			this._output.Append('{');
			bool flag = false;
			foreach (object obj in stringDictionary)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				if (this._params.SerializeNullValues || dictionaryEntry.Value != null)
				{
					if (flag)
					{
						this._output.Append(',');
					}
					string text = (string)dictionaryEntry.Key;
					if (this._params.SerializeToLowerCaseNames)
					{
						this.WritePair(text.ToLower(), dictionaryEntry.Value);
					}
					else
					{
						this.WritePair(text, dictionaryEntry.Value);
					}
					flag = true;
				}
			}
			this._output.Append('}');
		}

		// Token: 0x060026AA RID: 9898 RVA: 0x000B70E0 File Offset: 0x000B52E0
		private void WriteCustom(object obj)
		{
			Serialize serialize;
			Reflection.Instance._customSerializer.TryGetValue(obj.GetType(), out serialize);
			this.WriteStringFast(serialize(obj));
		}

		// Token: 0x060026AB RID: 9899 RVA: 0x000B7114 File Offset: 0x000B5314
		private void WriteEnum(Enum e)
		{
			if (this._params.UseValuesOfEnums)
			{
				this.WriteValue(Convert.ToInt32(e));
			}
			else
			{
				this.WriteStringFast(e.ToString());
			}
		}

		// Token: 0x060026AC RID: 9900 RVA: 0x000B7154 File Offset: 0x000B5354
		private void WriteGuid(Guid g)
		{
			if (!this._params.UseFastGuid)
			{
				this.WriteStringFast(g.ToString());
			}
			else
			{
				this.WriteBytes(g.ToByteArray());
			}
		}

		// Token: 0x060026AD RID: 9901 RVA: 0x000B7190 File Offset: 0x000B5390
		private void WriteBytes(byte[] bytes)
		{
			this.WriteStringFast(Convert.ToBase64String(bytes, 0, bytes.Length));
		}

		// Token: 0x060026AE RID: 9902 RVA: 0x000B71A4 File Offset: 0x000B53A4
		private void WriteDateTime(DateTime dateTime)
		{
			DateTime dateTime2 = dateTime;
			if (this._params.UseUTCDateTime)
			{
				dateTime2 = dateTime.ToUniversalTime();
			}
			this._output.Append('"');
			this._output.Append(dateTime2.Year.ToString("0000", NumberFormatInfo.InvariantInfo));
			this._output.Append('-');
			this._output.Append(dateTime2.Month.ToString("00", NumberFormatInfo.InvariantInfo));
			this._output.Append('-');
			this._output.Append(dateTime2.Day.ToString("00", NumberFormatInfo.InvariantInfo));
			this._output.Append('T');
			this._output.Append(dateTime2.Hour.ToString("00", NumberFormatInfo.InvariantInfo));
			this._output.Append(':');
			this._output.Append(dateTime2.Minute.ToString("00", NumberFormatInfo.InvariantInfo));
			this._output.Append(':');
			this._output.Append(dateTime2.Second.ToString("00", NumberFormatInfo.InvariantInfo));
			if (this._params.DateTimeMilliseconds)
			{
				this._output.Append('.');
				this._output.Append(dateTime2.Millisecond.ToString("000", NumberFormatInfo.InvariantInfo));
			}
			if (this._params.UseUTCDateTime)
			{
				this._output.Append('Z');
			}
			this._output.Append('"');
		}

		// Token: 0x060026AF RID: 9903 RVA: 0x000B7370 File Offset: 0x000B5570
		private void WriteObject(object obj)
		{
			int num = 0;
			if (!this._cirobj.TryGetValue(obj, out num))
			{
				this._cirobj.Add(obj, this._cirobj.Count + 1);
			}
			else if (this._current_depth > 0 && !this._params.InlineCircularReferences)
			{
				this._output.Append("{\"$i\":");
				this._output.Append(num.ToString());
				this._output.Append("}");
				return;
			}
			if (!this._params.UsingGlobalTypes)
			{
				this._output.Append('{');
			}
			else if (!this._TypesWritten)
			{
				this._output.Append('{');
				this._before = this._output.Length;
			}
			else
			{
				this._output.Append('{');
			}
			this._TypesWritten = true;
			this._current_depth++;
			if (this._current_depth > this._MAX_DEPTH)
			{
				throw new Exception("Serializer encountered maximum depth of " + this._MAX_DEPTH);
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			Type type = obj.GetType();
			bool flag = false;
			if (this._params.UseExtensions)
			{
				if (!this._params.UsingGlobalTypes)
				{
					this.WritePairFast("$type", Reflection.Instance.GetTypeAssemblyName(type));
				}
				else
				{
					int value = 0;
					string typeAssemblyName = Reflection.Instance.GetTypeAssemblyName(type);
					if (!this._globalTypes.TryGetValue(typeAssemblyName, out value))
					{
						value = this._globalTypes.Count + 1;
						this._globalTypes.Add(typeAssemblyName, value);
					}
					this.WritePairFast("$type", value.ToString());
				}
				flag = true;
			}
			Getters[] getters = Reflection.Instance.GetGetters(type, this._params.ShowReadOnlyProperties, this._params.IgnoreAttributes);
			int num2 = getters.Length;
			for (int i = 0; i < num2; i++)
			{
				Getters getters2 = getters[i];
				object obj2 = getters2.Getter(obj);
				if (this._params.SerializeNullValues || (obj2 != null && !(obj2 is DBNull)))
				{
					if (flag)
					{
						this._output.Append(',');
					}
					if (this._params.SerializeToLowerCaseNames)
					{
						this.WritePair(getters2.lcName, obj2);
					}
					else
					{
						this.WritePair(getters2.Name, obj2);
					}
					if (obj2 != null && this._params.UseExtensions)
					{
						Type type2 = obj2.GetType();
						if (type2 == typeof(object))
						{
							dictionary.Add(getters2.Name, type2.ToString());
						}
					}
					flag = true;
				}
			}
			if (dictionary.Count > 0 && this._params.UseExtensions)
			{
				this._output.Append(",\"$map\":");
				this.WriteStringDictionary(dictionary);
			}
			this._output.Append('}');
			this._current_depth--;
		}

		// Token: 0x060026B0 RID: 9904 RVA: 0x000B76A8 File Offset: 0x000B58A8
		private void WritePairFast(string name, string value)
		{
			this.WriteStringFast(name);
			this._output.Append(':');
			this.WriteStringFast(value);
		}

		// Token: 0x060026B1 RID: 9905 RVA: 0x000B76C8 File Offset: 0x000B58C8
		private void WritePair(string name, object value)
		{
			this.WriteStringFast(name);
			this._output.Append(':');
			this.WriteValue(value);
		}

		// Token: 0x060026B2 RID: 9906 RVA: 0x000B76E8 File Offset: 0x000B58E8
		private void WriteArray(IEnumerable array)
		{
			this._output.Append('[');
			bool flag = false;
			foreach (object obj in array)
			{
				if (flag)
				{
					this._output.Append(',');
				}
				this.WriteValue(obj);
				flag = true;
			}
			this._output.Append(']');
		}

		// Token: 0x060026B3 RID: 9907 RVA: 0x000B7784 File Offset: 0x000B5984
		private void WriteStringDictionary(IDictionary dic)
		{
			this._output.Append('{');
			bool flag = false;
			foreach (object obj in dic)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				if (this._params.SerializeNullValues || dictionaryEntry.Value != null)
				{
					if (flag)
					{
						this._output.Append(',');
					}
					string text = (string)dictionaryEntry.Key;
					if (this._params.SerializeToLowerCaseNames)
					{
						this.WritePair(text.ToLower(), dictionaryEntry.Value);
					}
					else
					{
						this.WritePair(text, dictionaryEntry.Value);
					}
					flag = true;
				}
			}
			this._output.Append('}');
		}

		// Token: 0x060026B4 RID: 9908 RVA: 0x000B7884 File Offset: 0x000B5A84
		private void WriteStringDictionary(IDictionary<string, object> dic)
		{
			this._output.Append('{');
			bool flag = false;
			foreach (KeyValuePair<string, object> keyValuePair in dic)
			{
				if (this._params.SerializeNullValues || keyValuePair.Value != null)
				{
					if (flag)
					{
						this._output.Append(',');
					}
					string key = keyValuePair.Key;
					if (this._params.SerializeToLowerCaseNames)
					{
						this.WritePair(key.ToLower(), keyValuePair.Value);
					}
					else
					{
						this.WritePair(key, keyValuePair.Value);
					}
					flag = true;
				}
			}
			this._output.Append('}');
		}

		// Token: 0x060026B5 RID: 9909 RVA: 0x000B7970 File Offset: 0x000B5B70
		private void WriteDictionary(IDictionary dic)
		{
			this._output.Append('[');
			bool flag = false;
			foreach (object obj in dic)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				if (flag)
				{
					this._output.Append(',');
				}
				this._output.Append('{');
				this.WritePair("k", dictionaryEntry.Key);
				this._output.Append(",");
				this.WritePair("v", dictionaryEntry.Value);
				this._output.Append('}');
				flag = true;
			}
			this._output.Append(']');
		}

		// Token: 0x060026B6 RID: 9910 RVA: 0x000B7A58 File Offset: 0x000B5C58
		private void WriteStringFast(string s)
		{
			this._output.Append('"');
			this._output.Append(s);
			this._output.Append('"');
		}

		// Token: 0x060026B7 RID: 9911 RVA: 0x000B7A84 File Offset: 0x000B5C84
		private void WriteString(string s)
		{
			this._output.Append('"');
			int num = -1;
			int length = s.Length;
			int i = 0;
			while (i < length)
			{
				char c = s[i];
				if (this._useEscapedUnicode)
				{
					if (c < ' ' || c >= '\u0080' || c == '"' || c == '\\')
					{
						goto IL_9D;
					}
					if (num == -1)
					{
						num = i;
					}
				}
				else
				{
					if (c == '\t' || c == '\n' || c == '\r' || c == '"' || c == '\\')
					{
						goto IL_9D;
					}
					if (num == -1)
					{
						num = i;
					}
				}
				IL_1A4:
				i++;
				continue;
				IL_9D:
				if (num != -1)
				{
					this._output.Append(s, num, i - num);
					num = -1;
				}
				char c2 = c;
				switch (c2)
				{
				case '\t':
					this._output.Append("\\t");
					goto IL_1A4;
				case '\n':
					this._output.Append("\\n");
					goto IL_1A4;
				default:
					if (c2 != '"' && c2 != '\\')
					{
						if (this._useEscapedUnicode)
						{
							this._output.Append("\\u");
							StringBuilder output = this._output;
							int num2 = (int)c;
							output.Append(num2.ToString("X4", NumberFormatInfo.InvariantInfo));
						}
						else
						{
							this._output.Append(c);
						}
						goto IL_1A4;
					}
					this._output.Append('\\');
					this._output.Append(c);
					goto IL_1A4;
				case '\r':
					this._output.Append("\\r");
					goto IL_1A4;
				}
			}
			if (num != -1)
			{
				this._output.Append(s, num, s.Length - num);
			}
			this._output.Append('"');
		}

		// Token: 0x04001BEE RID: 7150
		private StringBuilder _output = new StringBuilder();

		// Token: 0x04001BEF RID: 7151
		private int _before;

		// Token: 0x04001BF0 RID: 7152
		private int _MAX_DEPTH = 20;

		// Token: 0x04001BF1 RID: 7153
		private int _current_depth;

		// Token: 0x04001BF2 RID: 7154
		private Dictionary<string, int> _globalTypes = new Dictionary<string, int>();

		// Token: 0x04001BF3 RID: 7155
		private Dictionary<object, int> _cirobj = new Dictionary<object, int>();

		// Token: 0x04001BF4 RID: 7156
		private JSONParameters _params;

		// Token: 0x04001BF5 RID: 7157
		private bool _useEscapedUnicode;

		// Token: 0x04001BF6 RID: 7158
		private bool _TypesWritten;
	}
}
