using System;
using System.Collections.Generic;
using System.Text;
using LitJson;

namespace SocialPoint.Attributes
{
	// Token: 0x0200048F RID: 1167
	public class LitJsonAttrSerializer : IAttrSerializer
	{
		// Token: 0x06002646 RID: 9798 RVA: 0x000B3D24 File Offset: 0x000B1F24
		public void Serialize(Attr attr, JsonWriter writer)
		{
			if (attr == null)
			{
				return;
			}
			switch (attr.AttrType)
			{
			case AttrType.EMPTY:
				writer.Write(null);
				break;
			case AttrType.VALUE:
				this.SerializeValue((AttrValue)attr, writer);
				break;
			case AttrType.DICTIONARY:
				this.SerializeDic((AttrDic)attr, writer);
				break;
			case AttrType.LIST:
				this.SerializeList((AttrList)attr, writer);
				break;
			default:
				throw new InvalidOperationException("Unsupported attr type.");
			}
		}

		// Token: 0x06002647 RID: 9799 RVA: 0x000B3DB0 File Offset: 0x000B1FB0
		public void SerializeDic(AttrDic attr, JsonWriter writer)
		{
			if (attr == null)
			{
				return;
			}
			writer.WriteObjectStart();
			foreach (KeyValuePair<string, Attr> keyValuePair in attr)
			{
				writer.WritePropertyName(keyValuePair.Key);
				this.Serialize(keyValuePair.Value, writer);
			}
			writer.WriteObjectEnd();
		}

		// Token: 0x06002648 RID: 9800 RVA: 0x000B3E3C File Offset: 0x000B203C
		public void SerializeList(AttrList attr, JsonWriter writer)
		{
			if (attr == null)
			{
				return;
			}
			writer.WriteArrayStart();
			foreach (Attr attr2 in attr)
			{
				this.Serialize(attr2, writer);
			}
			writer.WriteArrayEnd();
		}

		// Token: 0x06002649 RID: 9801 RVA: 0x000B3EB4 File Offset: 0x000B20B4
		public void SerializeValue(AttrValue attr, JsonWriter writer)
		{
			if (attr == null)
			{
				return;
			}
			switch (attr.AttrValueType)
			{
			case AttrValueType.EMPTY:
				writer.Write(null);
				break;
			case AttrValueType.STRING:
				writer.Write(attr.ToString());
				break;
			case AttrValueType.BOOL:
				writer.Write(attr.ToBool());
				break;
			case AttrValueType.INT:
				writer.Write(attr.ToInt());
				break;
			case AttrValueType.LONG:
				writer.Write(attr.ToLong());
				break;
			case AttrValueType.FLOAT:
				writer.Write((double)attr.ToFloat());
				break;
			case AttrValueType.DOUBLE:
				writer.Write(attr.ToDouble());
				break;
			default:
				throw new InvalidOperationException("Unsupported attr value type.");
			}
		}

		// Token: 0x0600264A RID: 9802 RVA: 0x000B3F7C File Offset: 0x000B217C
		public byte[] Serialize(Attr attr)
		{
			return Encoding.UTF8.GetBytes(this.SerializeString(attr));
		}

		// Token: 0x0600264B RID: 9803 RVA: 0x000B3F90 File Offset: 0x000B2190
		public string SerializeString(Attr attr)
		{
			if (attr.AttrType == AttrType.VALUE)
			{
				AttrValue attrValue = attr as AttrValue;
				if (attrValue.AttrValueType == AttrValueType.STRING)
				{
					string str = attr.ToString().Replace(LitJsonAttrSerializer.kQuoteString, LitJsonAttrSerializer.kEscapeString + LitJsonAttrSerializer.kQuoteString);
					return LitJsonAttrSerializer.kQuoteString + str + LitJsonAttrSerializer.kQuoteString;
				}
				return attr.ToString();
			}
			else
			{
				if (attr.AttrType == AttrType.EMPTY)
				{
					return LitJsonAttrSerializer.NullString;
				}
				JsonWriter jsonWriter = new JsonWriter();
				jsonWriter.PrettyPrint = this.PrettyPrint;
				this.Serialize(attr, jsonWriter);
				return jsonWriter.ToString();
			}
		}

		// Token: 0x04001BAF RID: 7087
		public bool PrettyPrint;

		// Token: 0x04001BB0 RID: 7088
		private static readonly string NullString = "null";

		// Token: 0x04001BB1 RID: 7089
		private static readonly string kQuoteString = "\"";

		// Token: 0x04001BB2 RID: 7090
		private static readonly string kEscapeString = "\\";
	}
}
