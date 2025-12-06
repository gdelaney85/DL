using System;
using SocialPoint.Attributes;

namespace SocialPoint.AssetSerializer.Utils.JsonSerialization
{
	// Token: 0x0200046E RID: 1134
	public class JsonData
	{
		// Token: 0x060024DF RID: 9439 RVA: 0x000AFD20 File Offset: 0x000ADF20
		public JsonData()
		{
			this.attr = new Attr(AttrType.UNKNOWN);
		}

		// Token: 0x060024E0 RID: 9440 RVA: 0x000AFD34 File Offset: 0x000ADF34
		public JsonData(Attr _attr)
		{
			this.attr = _attr;
		}

		// Token: 0x060024E1 RID: 9441 RVA: 0x000AFD44 File Offset: 0x000ADF44
		public static JsonData Parse(string data, IAttrParser attrParser = null)
		{
			IAttrParser attrParser2 = attrParser ?? new JsonAttrParser();
			Attr data2 = attrParser2.ParseString(data);
			return (JsonData)data2;
		}

		// Token: 0x17000599 RID: 1433
		public JsonData this[int index]
		{
			get
			{
				if (JsonData.IsAttrNull(this.attr.AsList[index]))
				{
					return null;
				}
				return (JsonData)this.attr.AsList[index];
			}
			set
			{
				this.attr.AsList.Set((Attr)value, index);
			}
		}

		// Token: 0x1700059A RID: 1434
		// (get) Token: 0x060024E4 RID: 9444 RVA: 0x000AFDCC File Offset: 0x000ADFCC
		public int Count
		{
			get
			{
				return this.attr.AsList.Count;
			}
		}

		// Token: 0x1700059B RID: 1435
		public JsonData this[string key]
		{
			get
			{
				if (JsonData.IsAttrNull(this.attr.AsDic[key]))
				{
					return null;
				}
				return (JsonData)this.attr.AsDic[key];
			}
			set
			{
				this.attr.AsDic[key] = (Attr)value;
			}
		}

		// Token: 0x060024E7 RID: 9447 RVA: 0x000AFE3C File Offset: 0x000AE03C
		public bool ContainsKey(string key)
		{
			return !JsonData.IsAttrNull(this.attr) && this.attr.AsDic.ContainsKey(key);
		}

		// Token: 0x060024E8 RID: 9448 RVA: 0x000AFE64 File Offset: 0x000AE064
		public override string ToString()
		{
			return this.attr.ToString();
		}

		// Token: 0x060024E9 RID: 9449 RVA: 0x000AFE74 File Offset: 0x000AE074
		public static bool IsAttrNull(Attr attr)
		{
			return attr == null || attr.AttrType == AttrType.EMPTY;
		}

		// Token: 0x060024EA RID: 9450 RVA: 0x000AFE90 File Offset: 0x000AE090
		public static explicit operator bool(JsonData data)
		{
			if (!data.attr.IsValue || data.attr.AsValue.AttrValueType != AttrValueType.BOOL)
			{
				throw new InvalidCastException("Instance of JsonData doesn't hold a boolean");
			}
			return data.attr.AsValue.ToBool();
		}

		// Token: 0x060024EB RID: 9451 RVA: 0x000AFEE0 File Offset: 0x000AE0E0
		public static explicit operator string(JsonData data)
		{
			if (!data.attr.IsValue || data.attr.AsValue.AttrValueType != AttrValueType.STRING)
			{
				throw new InvalidCastException("Instance of JsonData doesn't hold a string");
			}
			return data.attr.AsValue.ToString();
		}

		// Token: 0x060024EC RID: 9452 RVA: 0x000AFF30 File Offset: 0x000AE130
		public static explicit operator double(JsonData data)
		{
			if (!data.attr.IsValue || (data.attr.AsValue.AttrValueType != AttrValueType.DOUBLE && data.attr.AsValue.AttrValueType != AttrValueType.FLOAT && data.attr.AsValue.AttrValueType != AttrValueType.LONG && data.attr.AsValue.AttrValueType != AttrValueType.INT))
			{
				throw new InvalidCastException("Instance of JsonData doesn't hold a double");
			}
			double num;
			if (data.attr.AsValue.AttrValueType != AttrValueType.DOUBLE)
			{
				if (!double.TryParse(data.attr.AsValue.ToString(), out num))
				{
					throw new InvalidCastException(string.Format("Instance of JsonData holds a {0} but not a double", num.GetType()));
				}
			}
			else
			{
				num = (double)data.attr.AsValue.ToLong();
			}
			return num;
		}

		// Token: 0x060024ED RID: 9453 RVA: 0x000B0018 File Offset: 0x000AE218
		public static explicit operator long(JsonData data)
		{
			if (!data.attr.IsValue || (data.attr.AsValue.AttrValueType != AttrValueType.LONG && data.attr.AsValue.AttrValueType != AttrValueType.INT && data.attr.AsValue.AttrValueType != AttrValueType.DOUBLE && data.attr.AsValue.AttrValueType != AttrValueType.FLOAT))
			{
				throw new InvalidCastException("Instance of JsonData doesn't hold a long");
			}
			long num;
			if (data.attr.AsValue.AttrValueType != AttrValueType.LONG)
			{
				if (!long.TryParse(data.attr.AsValue.ToString(), out num))
				{
					throw new InvalidCastException(string.Format("Instance of JsonData holds a {0} but not a long", num.GetType()));
				}
			}
			else
			{
				num = data.attr.AsValue.ToLong();
			}
			return num;
		}

		// Token: 0x060024EE RID: 9454 RVA: 0x000B00FC File Offset: 0x000AE2FC
		public static explicit operator int(JsonData data)
		{
			if (!data.attr.IsValue || (data.attr.AsValue.AttrValueType != AttrValueType.INT && data.attr.AsValue.AttrValueType != AttrValueType.LONG && data.attr.AsValue.AttrValueType != AttrValueType.DOUBLE && data.attr.AsValue.AttrValueType != AttrValueType.FLOAT))
			{
				throw new InvalidCastException("Instance of JsonData doesn't hold an int");
			}
			int num;
			if (data.attr.AsValue.AttrValueType != AttrValueType.INT)
			{
				if (!int.TryParse(data.attr.AsValue.ToString(), out num))
				{
					throw new InvalidCastException(string.Format("Instance of JsonData holds a {0} but not an int", num.GetType()));
				}
			}
			else
			{
				num = data.attr.AsValue.ToInt();
			}
			return num;
		}

		// Token: 0x060024EF RID: 9455 RVA: 0x000B01E0 File Offset: 0x000AE3E0
		public static explicit operator JsonData(Attr data)
		{
			return new JsonData(data);
		}

		// Token: 0x060024F0 RID: 9456 RVA: 0x000B01F8 File Offset: 0x000AE3F8
		public static explicit operator Attr(JsonData data)
		{
			return data.attr;
		}

		// Token: 0x04001B5B RID: 7003
		private Attr attr;
	}
}
