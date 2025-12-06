using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using SocialPoint.Attributes;

namespace SocialPoint.AssetSerializer.Utils.JsonSerialization
{
	// Token: 0x0200046F RID: 1135
	public class JsonWriter
	{
		// Token: 0x060024F1 RID: 9457 RVA: 0x000B0210 File Offset: 0x000AE410
		public JsonWriter(StringBuilder stringBuilder)
		{
			this.inst_str_builder = stringBuilder;
			this.writer = new StringWriter(this.inst_str_builder);
			this.currentProperty = string.Empty;
			this.contextStack = new Stack<Attr>();
		}

		// Token: 0x060024F2 RID: 9458 RVA: 0x000B0254 File Offset: 0x000AE454
		public override string ToString()
		{
			if (this.inst_str_builder == null)
			{
				return string.Empty;
			}
			return this.inst_str_builder.ToString();
		}

		// Token: 0x060024F3 RID: 9459 RVA: 0x000B0274 File Offset: 0x000AE474
		private bool HasReachedEnd()
		{
			return !JsonData.IsAttrNull(this.root) && this.contextStack.Count == 0;
		}

		// Token: 0x060024F4 RID: 9460 RVA: 0x000B0298 File Offset: 0x000AE498
		private void WritoToStringBuilder()
		{
			this.writer.Write(new LitJsonAttrSerializer().SerializeString(this.root));
		}

		// Token: 0x060024F5 RID: 9461 RVA: 0x000B02B8 File Offset: 0x000AE4B8
		public void Write(object value)
		{
			if (this.contextStack.Count == 0)
			{
				throw new Exception("JsonSerializer: 'Write' on empty stack");
			}
			if (value == null)
			{
				if (this.contextStack.Peek().IsList)
				{
					this.contextStack.Peek().AsList.Add(new AttrEmpty());
				}
				else
				{
					if (this.currentProperty == string.Empty)
					{
						throw new Exception("JsonSerializer: 'Write' in dict without property defined");
					}
					this.contextStack.Peek().AsDic[this.currentProperty] = new AttrEmpty();
					this.currentProperty = string.Empty;
				}
			}
			else if (value is bool)
			{
				this.WriteBool((bool)value);
			}
			else if (value is double)
			{
				this.WriteDouble((double)value);
			}
			else if (value is float)
			{
				this.WriteFloat((float)value);
			}
			else if (value is int)
			{
				this.WriteInt((int)value);
			}
			else if (value is long)
			{
				this.WriteLong((long)value);
			}
			else
			{
				if (!(value is string))
				{
					throw new Exception(string.Format("JsonSerializer: 'Write' of unsupported type {0}", value.GetType()));
				}
				this.WriteString((string)value);
			}
		}

		// Token: 0x060024F6 RID: 9462 RVA: 0x000B042C File Offset: 0x000AE62C
		private void WriteBool(bool boolean)
		{
			if (this.contextStack.Peek().IsList)
			{
				this.contextStack.Peek().AsList.AddValue(string.Empty, boolean);
			}
			else
			{
				if (this.currentProperty == string.Empty)
				{
					throw new Exception("JsonSerializer: 'Write' in dict without property defined");
				}
				this.contextStack.Peek().AsDic[this.currentProperty] = new AttrBool(boolean);
				this.currentProperty = string.Empty;
			}
		}

		// Token: 0x060024F7 RID: 9463 RVA: 0x000B04BC File Offset: 0x000AE6BC
		private void WriteDouble(double number)
		{
			if (this.contextStack.Peek().IsList)
			{
				this.contextStack.Peek().AsList.AddValue(number);
			}
			else
			{
				if (this.currentProperty == string.Empty)
				{
					throw new Exception("JsonSerializer: 'Write' in dict without property defined");
				}
				this.contextStack.Peek().AsDic[this.currentProperty] = new AttrDouble(number);
				this.currentProperty = string.Empty;
			}
		}

		// Token: 0x060024F8 RID: 9464 RVA: 0x000B0548 File Offset: 0x000AE748
		private void WriteFloat(float number)
		{
			double num = double.Parse(number.ToString());
			if (this.contextStack.Peek().IsList)
			{
				this.contextStack.Peek().AsList.AddValue(num);
			}
			else
			{
				if (this.currentProperty == string.Empty)
				{
					throw new Exception("JsonSerializer: 'Write' in dict without property defined");
				}
				this.contextStack.Peek().AsDic[this.currentProperty] = new AttrDouble(num);
				this.currentProperty = string.Empty;
			}
		}

		// Token: 0x060024F9 RID: 9465 RVA: 0x000B05E0 File Offset: 0x000AE7E0
		private void WriteInt(int number)
		{
			if (this.contextStack.Peek().IsList)
			{
				this.contextStack.Peek().AsList.AddValue(number);
			}
			else
			{
				if (this.currentProperty == string.Empty)
				{
					throw new Exception("JsonSerializer: 'Write' in dict without property defined");
				}
				this.contextStack.Peek().AsDic[this.currentProperty] = new AttrInt(number);
				this.currentProperty = string.Empty;
			}
		}

		// Token: 0x060024FA RID: 9466 RVA: 0x000B066C File Offset: 0x000AE86C
		private void WriteLong(long number)
		{
			if (this.contextStack.Peek().IsList)
			{
				this.contextStack.Peek().AsList.AddValue(number);
			}
			else
			{
				if (this.currentProperty == string.Empty)
				{
					throw new Exception("JsonSerializer: 'Write' in dict without property defined");
				}
				this.contextStack.Peek().AsDic[this.currentProperty] = new AttrLong(number);
				this.currentProperty = string.Empty;
			}
		}

		// Token: 0x060024FB RID: 9467 RVA: 0x000B06F8 File Offset: 0x000AE8F8
		private void WriteString(string str)
		{
			if (this.contextStack.Peek().IsList)
			{
				this.contextStack.Peek().AsList.AddValue(str);
			}
			else
			{
				if (this.currentProperty == string.Empty)
				{
					throw new Exception("JsonSerializer: 'Write' in dict without property defined");
				}
				this.contextStack.Peek().AsDic[this.currentProperty] = new AttrString(str);
				this.currentProperty = string.Empty;
			}
		}

		// Token: 0x060024FC RID: 9468 RVA: 0x000B0784 File Offset: 0x000AE984
		public void WriteArrayStart()
		{
			AttrList attrList = new AttrList(null);
			if (this.contextStack.Count == 0)
			{
				if (!JsonData.IsAttrNull(this.root))
				{
					throw new Exception("JsonSerializer: 'WriteArrayStart' called after serializer end");
				}
				this.root = attrList;
			}
			else if (this.contextStack.Peek().IsList)
			{
				this.contextStack.Peek().AsList.Add(attrList);
			}
			else
			{
				if (this.currentProperty == string.Empty)
				{
					throw new Exception("JsonSerializer: 'WriteArrayStart' in dict without property defined");
				}
				this.contextStack.Peek().AsDic[this.currentProperty] = attrList;
				this.currentProperty = string.Empty;
			}
			this.contextStack.Push(attrList);
		}

		// Token: 0x060024FD RID: 9469 RVA: 0x000B0854 File Offset: 0x000AEA54
		public void WriteArrayEnd()
		{
			if (this.contextStack.Count == 0)
			{
				throw new Exception("JsonSerializer: 'WriteArrayEnd' on empty stack");
			}
			if (this.contextStack.Peek().IsList)
			{
				this.contextStack.Pop();
				if (this.HasReachedEnd())
				{
					this.WritoToStringBuilder();
				}
				return;
			}
			throw new Exception("JsonSerializer: 'WriteArrayEnd' called on non array definition");
		}

		// Token: 0x060024FE RID: 9470 RVA: 0x000B08C0 File Offset: 0x000AEAC0
		public void WriteObjectStart()
		{
			AttrDic attrDic = new AttrDic(null);
			if (this.contextStack.Count == 0)
			{
				if (!JsonData.IsAttrNull(this.root))
				{
					throw new Exception("JsonSerializer: 'WriteObjectStart' called after serializer end");
				}
				this.root = attrDic;
			}
			else if (this.contextStack.Peek().IsList)
			{
				this.contextStack.Peek().AsList.Add(attrDic);
			}
			else
			{
				if (this.currentProperty == string.Empty)
				{
					throw new Exception("JsonSerializer: 'WriteObjectStart' in dict without property defined");
				}
				this.contextStack.Peek().AsDic[this.currentProperty] = attrDic;
				this.currentProperty = string.Empty;
			}
			this.contextStack.Push(attrDic);
		}

		// Token: 0x060024FF RID: 9471 RVA: 0x000B0990 File Offset: 0x000AEB90
		public void WriteObjectEnd()
		{
			if (this.contextStack.Count == 0)
			{
				throw new Exception("JsonSerializer: 'WriteObjectEnd' on empty stack");
			}
			if (this.contextStack.Peek().IsDic)
			{
				this.contextStack.Pop();
				if (this.HasReachedEnd())
				{
					this.WritoToStringBuilder();
				}
				return;
			}
			throw new Exception("JsonSerializer: 'WriteObjectEnd' called on non dict definition");
		}

		// Token: 0x06002500 RID: 9472 RVA: 0x000B09FC File Offset: 0x000AEBFC
		public void WritePropertyName(string property_name)
		{
			if (this.contextStack.Count == 0)
			{
				throw new Exception("JsonSerializer: 'WritePropertyName' on empty stack");
			}
			if (this.currentProperty != string.Empty)
			{
				throw new Exception("JsonSerializer: 'WritePropertyName' while an already current property is active");
			}
			if (this.contextStack.Peek().IsDic)
			{
				this.currentProperty = property_name;
				this.contextStack.Peek().AsDic[property_name] = null;
				return;
			}
			throw new Exception("JsonSerializer: 'WritePropertyName' called on non dict definition");
		}

		// Token: 0x04001B5C RID: 7004
		private string currentProperty;

		// Token: 0x04001B5D RID: 7005
		private Stack<Attr> contextStack;

		// Token: 0x04001B5E RID: 7006
		private Attr root;

		// Token: 0x04001B5F RID: 7007
		private StringBuilder inst_str_builder;

		// Token: 0x04001B60 RID: 7008
		private TextWriter writer;
	}
}
