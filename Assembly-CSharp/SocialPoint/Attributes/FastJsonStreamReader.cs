using System;
using System.Collections.Generic;
using System.Text;
using fastJSON;

namespace SocialPoint.Attributes
{
	// Token: 0x02000482 RID: 1154
	public class FastJsonStreamReader : IStreamReader
	{
		// Token: 0x06002609 RID: 9737 RVA: 0x000B2EA4 File Offset: 0x000B10A4
		public FastJsonStreamReader(byte[] data) : this(Encoding.UTF8.GetString(data))
		{
		}

		// Token: 0x0600260A RID: 9738 RVA: 0x000B2EB8 File Offset: 0x000B10B8
		public FastJsonStreamReader(string data)
		{
			this._parser = new JsonParser(data);
		}

		// Token: 0x170005B5 RID: 1461
		// (get) Token: 0x0600260B RID: 9739 RVA: 0x000B2ED8 File Offset: 0x000B10D8
		public StreamToken Token
		{
			get
			{
				return this._currentToken;
			}
		}

		// Token: 0x170005B6 RID: 1462
		// (get) Token: 0x0600260C RID: 9740 RVA: 0x000B2EE0 File Offset: 0x000B10E0
		public object Value
		{
			get
			{
				return this._currentValue;
			}
		}

		// Token: 0x0600260D RID: 9741 RVA: 0x000B2EE8 File Offset: 0x000B10E8
		private void UpdateCurrentTokenAndValue()
		{
			this._currentValue = null;
			switch (this._parser.CurrentToken)
			{
			case JsonParser.Token.Curly_Open:
				this._containers.Push(true);
				this._expectedPropertyNameToken = true;
				this._currentToken = StreamToken.ObjectStart;
				return;
			case JsonParser.Token.Curly_Close:
				this._containers.Pop();
				this._expectedPropertyNameToken = false;
				this._currentToken = StreamToken.ObjectEnd;
				return;
			case JsonParser.Token.Squared_Open:
				this._containers.Push(false);
				this._currentToken = StreamToken.ArrayStart;
				return;
			case JsonParser.Token.Squared_Close:
				this._containers.Pop();
				this._currentToken = StreamToken.ArrayEnd;
				return;
			case JsonParser.Token.String:
				if (this._expectedPropertyNameToken && this._containers.Peek())
				{
					this._currentToken = StreamToken.PropertyName;
				}
				else
				{
					this._currentToken = StreamToken.String;
				}
				this._currentValue = this._parser.CurrentValue;
				this._expectedPropertyNameToken = false;
				return;
			case JsonParser.Token.Number:
				if (this._parser.CurrentValue is double)
				{
					this._currentToken = StreamToken.Double;
					this._currentValue = this._parser.CurrentValue;
				}
				else
				{
					long num = (long)this._parser.CurrentValue;
					if (num >= -2147483648L && num <= 2147483647L)
					{
						this._currentValue = (int)num;
						this._currentToken = StreamToken.Int;
					}
					else
					{
						this._currentValue = num;
						this._currentToken = StreamToken.Long;
					}
				}
				return;
			case JsonParser.Token.True:
			case JsonParser.Token.False:
				this._currentToken = StreamToken.Boolean;
				this._currentValue = this._parser.CurrentValue;
				return;
			case JsonParser.Token.Null:
				this._currentToken = StreamToken.Null;
				return;
			}
			this._currentToken = StreamToken.None;
			this._currentValue = null;
		}

		// Token: 0x0600260E RID: 9742 RVA: 0x000B30C4 File Offset: 0x000B12C4
		public bool Read()
		{
			bool flag = this._parser.Read();
			if (flag)
			{
				if (this._parser.CurrentToken == JsonParser.Token.Comma)
				{
					this._expectedPropertyNameToken = true;
					return this.Read();
				}
				if (this._parser.CurrentToken == JsonParser.Token.Colon)
				{
					return this.Read();
				}
				this._currentValue = this._parser.CurrentValue;
				this.UpdateCurrentTokenAndValue();
			}
			else
			{
				this._currentToken = StreamToken.None;
				this._currentValue = null;
			}
			return flag;
		}

		// Token: 0x04001B8F RID: 7055
		private JsonParser _parser;

		// Token: 0x04001B90 RID: 7056
		private bool _expectedPropertyNameToken;

		// Token: 0x04001B91 RID: 7057
		private Stack<bool> _containers = new Stack<bool>();

		// Token: 0x04001B92 RID: 7058
		private StreamToken _currentToken;

		// Token: 0x04001B93 RID: 7059
		private object _currentValue;
	}
}
