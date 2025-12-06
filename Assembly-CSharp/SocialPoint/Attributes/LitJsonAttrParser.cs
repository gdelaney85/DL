using System;
using System.Runtime.Serialization;
using System.Text;
using LitJson;

namespace SocialPoint.Attributes
{
	// Token: 0x0200048E RID: 1166
	public class LitJsonAttrParser : IAttrParser
	{
		// Token: 0x0600263E RID: 9790 RVA: 0x000B394C File Offset: 0x000B1B4C
		private AttrDic ParseObject(JsonReader reader)
		{
			AttrDic attrDic = new AttrDic(null);
			while (reader.Read())
			{
				if (reader.Token == JsonToken.ObjectEnd)
				{
					break;
				}
				if (reader.Token != JsonToken.PropertyName)
				{
					throw new InvalidOperationException("Trying to parse object without property name.");
				}
				string key = (string)reader.Value;
				reader.Read();
				attrDic.Set(key, this.Parse(reader));
			}
			return attrDic;
		}

		// Token: 0x0600263F RID: 9791 RVA: 0x000B39BC File Offset: 0x000B1BBC
		private AttrList ParseArray(JsonReader reader)
		{
			AttrList attrList = new AttrList(null);
			while (reader.Read())
			{
				if (reader.Token == JsonToken.ArrayEnd)
				{
					break;
				}
				attrList.Add(this.Parse(reader));
			}
			return attrList;
		}

		// Token: 0x06002640 RID: 9792 RVA: 0x000B3A00 File Offset: 0x000B1C00
		private Attr ParseValue(JsonReader reader)
		{
			if (reader.Token == JsonToken.Boolean)
			{
				return new AttrBool((bool)reader.Value);
			}
			if (reader.Token == JsonToken.Int)
			{
				return new AttrInt((int)reader.Value);
			}
			if (reader.Token == JsonToken.Long)
			{
				return new AttrLong((long)reader.Value);
			}
			if (reader.Token == JsonToken.Double)
			{
				return new AttrDouble((double)reader.Value);
			}
			if (reader.Token == JsonToken.String)
			{
				return new AttrString((string)reader.Value);
			}
			if (reader.Token == JsonToken.Null)
			{
				return new AttrEmpty();
			}
			throw new InvalidOperationException("Unsupported attr value.");
		}

		// Token: 0x06002641 RID: 9793 RVA: 0x000B3AC0 File Offset: 0x000B1CC0
		private Attr Parse(JsonReader reader)
		{
			if (reader.Token == JsonToken.ObjectStart)
			{
				return this.ParseObject(reader);
			}
			if (reader.Token == JsonToken.ArrayStart)
			{
				return this.ParseArray(reader);
			}
			return this.ParseValue(reader);
		}

		// Token: 0x06002642 RID: 9794 RVA: 0x000B3AFC File Offset: 0x000B1CFC
		public Attr Parse(byte[] data)
		{
			return this.ParseString(Encoding.UTF8.GetString(data));
		}

		// Token: 0x06002643 RID: 9795 RVA: 0x000B3B10 File Offset: 0x000B1D10
		public Attr ParseString(string data)
		{
			data = data.Trim();
			if (data.StartsWith(LitJsonAttrParser.kQuoteString) && data.EndsWith(LitJsonAttrParser.kQuoteString) && data.Length >= 2 * LitJsonAttrParser.kQuoteString.Length)
			{
				data = data.Substring(LitJsonAttrParser.kQuoteString.Length, data.Length - 2 * LitJsonAttrParser.kQuoteString.Length);
				int num = 0;
				while (true && num < data.Length)
				{
					num = data.IndexOf(LitJsonAttrParser.kQuoteString, num + 1);
					if (num == -1)
					{
						break;
					}
					if (data.Substring(num - LitJsonAttrParser.kEscapeString.Length, LitJsonAttrParser.kEscapeString.Length) != LitJsonAttrParser.kEscapeString)
					{
						throw new SerializationException("Invalid string value.");
					}
				}
				data = data.Replace(LitJsonAttrParser.kEscapeString, string.Empty);
				return new AttrString(data);
			}
			string arg = string.Empty;
			try
			{
				JsonReader jsonReader = new JsonReader(data);
				if (jsonReader.Read())
				{
					return this.Parse(jsonReader);
				}
			}
			catch (JsonException ex)
			{
				arg = ex.Message;
			}
			bool v;
			if (bool.TryParse(data, out v))
			{
				return new AttrBool(v);
			}
			int v2;
			if (int.TryParse(data, out v2))
			{
				return new AttrInt(v2);
			}
			long v3;
			if (long.TryParse(data, out v3))
			{
				return new AttrLong(v3);
			}
			float num2;
			if (float.TryParse(data, out num2))
			{
				return new AttrDouble((double)num2);
			}
			double v4;
			if (double.TryParse(data, out v4))
			{
				return new AttrDouble(v4);
			}
			if (data.ToLower() == LitJsonAttrParser.kNullString || data.Length == 0)
			{
				return new AttrEmpty();
			}
			throw new SerializationException(string.Format("Error reading data: {0}", arg));
		}

		// Token: 0x04001BAC RID: 7084
		private static readonly string kNullString = "null";

		// Token: 0x04001BAD RID: 7085
		private static readonly string kQuoteString = "\"";

		// Token: 0x04001BAE RID: 7086
		private static readonly string kEscapeString = "\\";
	}
}
