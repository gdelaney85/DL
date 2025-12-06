using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace fastJSON
{
	// Token: 0x0200049A RID: 1178
	internal class JsonParser
	{
		// Token: 0x06002692 RID: 9874 RVA: 0x000B5F9C File Offset: 0x000B419C
		internal JsonParser(string json)
		{
			this.json = json;
		}

		// Token: 0x06002693 RID: 9875 RVA: 0x000B5FC0 File Offset: 0x000B41C0
		public object Decode()
		{
			return this.ParseValue();
		}

		// Token: 0x06002694 RID: 9876 RVA: 0x000B5FC8 File Offset: 0x000B41C8
		private Dictionary<string, object> ParseObject()
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			this.ConsumeToken();
			for (;;)
			{
				JsonParser.Token token = this.LookAhead();
				if (token == JsonParser.Token.Curly_Close)
				{
					break;
				}
				if (token != JsonParser.Token.Comma)
				{
					string key = this.ParseString();
					if (this.NextToken() != JsonParser.Token.Colon)
					{
						goto Block_3;
					}
					object value = this.ParseValue();
					dictionary[key] = value;
				}
				else
				{
					this.ConsumeToken();
				}
			}
			this.ConsumeToken();
			return dictionary;
			Block_3:
			throw new Exception("Expected colon at index " + this.index);
		}

		// Token: 0x06002695 RID: 9877 RVA: 0x000B6054 File Offset: 0x000B4254
		private List<object> ParseArray()
		{
			List<object> list = new List<object>();
			this.ConsumeToken();
			for (;;)
			{
				switch (this.LookAhead())
				{
				case JsonParser.Token.Squared_Close:
					goto IL_37;
				case JsonParser.Token.Colon:
					goto IL_3F;
				case JsonParser.Token.Comma:
					this.ConsumeToken();
					break;
				default:
					goto IL_3F;
				}
				continue;
				IL_3F:
				list.Add(this.ParseValue());
			}
			IL_37:
			this.ConsumeToken();
			return list;
		}

		// Token: 0x06002696 RID: 9878 RVA: 0x000B60B8 File Offset: 0x000B42B8
		private object ParseValue()
		{
			switch (this.LookAhead())
			{
			case JsonParser.Token.Curly_Open:
				return this.ParseObject();
			case JsonParser.Token.Squared_Open:
				return this.ParseArray();
			case JsonParser.Token.String:
				return this.ParseString();
			case JsonParser.Token.Number:
				return this.ParseNumber();
			case JsonParser.Token.True:
				this.ConsumeToken();
				return true;
			case JsonParser.Token.False:
				this.ConsumeToken();
				return false;
			case JsonParser.Token.Null:
				this.ConsumeToken();
				return null;
			}
			throw new Exception("Unrecognized token at index" + this.index);
		}

		// Token: 0x06002697 RID: 9879 RVA: 0x000B615C File Offset: 0x000B435C
		private string ParseString()
		{
			this.ConsumeToken();
			this.s.Length = 0;
			int num = -1;
			while (this.index < this.json.Length)
			{
				char c = this.json[this.index++];
				if (c == '"')
				{
					if (num != -1)
					{
						if (this.s.Length == 0)
						{
							return this.json.Substring(num, this.index - num - 1);
						}
						this.s.Append(this.json, num, this.index - num - 1);
					}
					return this.s.ToString();
				}
				if (c != '\\')
				{
					if (num == -1)
					{
						num = this.index - 1;
					}
				}
				else
				{
					if (this.index == this.json.Length)
					{
						break;
					}
					if (num != -1)
					{
						this.s.Append(this.json, num, this.index - num - 1);
						num = -1;
					}
					char c2 = this.json[this.index++];
					switch (c2)
					{
					case 'n':
						this.s.Append('\n');
						break;
					default:
						if (c2 != '"')
						{
							if (c2 != '/')
							{
								if (c2 != '\\')
								{
									if (c2 != 'b')
									{
										if (c2 == 'f')
										{
											this.s.Append('\f');
										}
									}
									else
									{
										this.s.Append('\b');
									}
								}
								else
								{
									this.s.Append('\\');
								}
							}
							else
							{
								this.s.Append('/');
							}
						}
						else
						{
							this.s.Append('"');
						}
						break;
					case 'r':
						this.s.Append('\r');
						break;
					case 't':
						this.s.Append('\t');
						break;
					case 'u':
					{
						int num2 = this.json.Length - this.index;
						if (num2 >= 4)
						{
							uint num3 = this.ParseUnicode(this.json[this.index], this.json[this.index + 1], this.json[this.index + 2], this.json[this.index + 3]);
							this.s.Append((char)num3);
							this.index += 4;
						}
						break;
					}
					}
				}
			}
			throw new Exception("Unexpectedly reached end of string");
		}

		// Token: 0x06002698 RID: 9880 RVA: 0x000B6424 File Offset: 0x000B4624
		private uint ParseSingleChar(char c1, uint multipliyer)
		{
			uint result = 0U;
			if (c1 >= '0' && c1 <= '9')
			{
				result = (uint)(c1 - '0') * multipliyer;
			}
			else if (c1 >= 'A' && c1 <= 'F')
			{
				result = (uint)(c1 - 'A' + '\n') * multipliyer;
			}
			else if (c1 >= 'a' && c1 <= 'f')
			{
				result = (uint)(c1 - 'a' + '\n') * multipliyer;
			}
			return result;
		}

		// Token: 0x06002699 RID: 9881 RVA: 0x000B648C File Offset: 0x000B468C
		private uint ParseUnicode(char c1, char c2, char c3, char c4)
		{
			uint num = this.ParseSingleChar(c1, 4096U);
			uint num2 = this.ParseSingleChar(c2, 256U);
			uint num3 = this.ParseSingleChar(c3, 16U);
			uint num4 = this.ParseSingleChar(c4, 1U);
			return num + num2 + num3 + num4;
		}

		// Token: 0x0600269A RID: 9882 RVA: 0x000B64D0 File Offset: 0x000B46D0
		private long CreateLong(string s)
		{
			long num = 0L;
			bool flag = false;
			foreach (char c in s)
			{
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
					num *= 10L;
					num += (long)(c - '0');
				}
			}
			return (!flag) ? num : (-num);
		}

		// Token: 0x0600269B RID: 9883 RVA: 0x000B6544 File Offset: 0x000B4744
		private object ParseNumber()
		{
			this.ConsumeToken();
			int num = this.index - 1;
			bool flag = false;
			while (this.index != this.json.Length)
			{
				char c = this.json[this.index];
				if ((c >= '0' && c <= '9') || c == '.' || c == '-' || c == '+' || c == 'e' || c == 'E')
				{
					if (c == '.' || c == 'e' || c == 'E')
					{
						flag = true;
					}
					if (++this.index != this.json.Length)
					{
						continue;
					}
				}
				IL_C7:
				if (flag)
				{
					string text = this.json.Substring(num, this.index - num);
					return double.Parse(text, NumberFormatInfo.InvariantInfo);
				}
				long num2;
				return JSON.CreateLong(out num2, this.json, num, this.index - num);
			}
			goto IL_C7;
		}

		// Token: 0x0600269C RID: 9884 RVA: 0x000B6660 File Offset: 0x000B4860
		public JsonParser.Token LookAhead()
		{
			if (this.lookAheadToken != JsonParser.Token.None)
			{
				return this.lookAheadToken;
			}
			return this.lookAheadToken = this.NextTokenCore();
		}

		// Token: 0x0600269D RID: 9885 RVA: 0x000B6690 File Offset: 0x000B4890
		private void ConsumeToken()
		{
			this.lookAheadToken = JsonParser.Token.None;
		}

		// Token: 0x0600269E RID: 9886 RVA: 0x000B669C File Offset: 0x000B489C
		private JsonParser.Token NextToken()
		{
			JsonParser.Token result = (this.lookAheadToken == JsonParser.Token.None) ? this.NextTokenCore() : this.lookAheadToken;
			this.lookAheadToken = JsonParser.Token.None;
			return result;
		}

		// Token: 0x0600269F RID: 9887 RVA: 0x000B66D0 File Offset: 0x000B48D0
		private JsonParser.Token NextTokenCore()
		{
			char c;
			while (this.index < this.json.Length)
			{
				c = this.json[this.index];
				if (c > ' ')
				{
					break;
				}
				if (c != ' ' && c != '\t' && c != '\n' && c != '\r' && c != '\0')
				{
					break;
				}
				this.index++;
			}
			if (this.index == this.json.Length)
			{
				return JsonParser.Token.None;
			}
			c = this.json[this.index];
			this.index++;
			char c2 = c;
			switch (c2)
			{
			case '+':
			case '-':
			case '.':
			case '0':
			case '1':
			case '2':
			case '3':
			case '4':
			case '5':
			case '6':
			case '7':
			case '8':
			case '9':
				return JsonParser.Token.Number;
			case ',':
				return JsonParser.Token.Comma;
			default:
				switch (c2)
				{
				case '[':
					return JsonParser.Token.Squared_Open;
				default:
					switch (c2)
					{
					case '{':
						return JsonParser.Token.Curly_Open;
					default:
						if (c2 == '"')
						{
							return JsonParser.Token.String;
						}
						if (c2 != 'T')
						{
							if (c2 == 'f')
							{
								break;
							}
							if (c2 != 'n')
							{
								if (c2 != 't')
								{
									goto IL_314;
								}
							}
							else
							{
								if (this.json.Length - this.index >= 3 && this.json[this.index] == 'u' && this.json[this.index + 1] == 'l' && this.json[this.index + 2] == 'l')
								{
									this.index += 3;
									return JsonParser.Token.Null;
								}
								goto IL_314;
							}
						}
						if (this.json.Length - this.index >= 3 && this.json[this.index] == 'r' && this.json[this.index + 1] == 'u' && this.json[this.index + 2] == 'e')
						{
							this.index += 3;
							return JsonParser.Token.True;
						}
						goto IL_314;
					case '}':
						return JsonParser.Token.Curly_Close;
					}
					break;
				case ']':
					return JsonParser.Token.Squared_Close;
				}
				break;
			case ':':
				return JsonParser.Token.Colon;
			case 'F':
				break;
			}
			if (this.json.Length - this.index >= 4 && this.json[this.index] == 'a' && this.json[this.index + 1] == 'l' && this.json[this.index + 2] == 's' && this.json[this.index + 3] == 'e')
			{
				this.index += 4;
				return JsonParser.Token.False;
			}
			IL_314:
			throw new Exception("Could not find token at index " + --this.index);
		}

		// Token: 0x170005BA RID: 1466
		// (get) Token: 0x060026A0 RID: 9888 RVA: 0x000B6A18 File Offset: 0x000B4C18
		// (set) Token: 0x060026A1 RID: 9889 RVA: 0x000B6A20 File Offset: 0x000B4C20
		public JsonParser.Token CurrentToken { get; protected set; }

		// Token: 0x170005BB RID: 1467
		// (get) Token: 0x060026A2 RID: 9890 RVA: 0x000B6A2C File Offset: 0x000B4C2C
		// (set) Token: 0x060026A3 RID: 9891 RVA: 0x000B6A34 File Offset: 0x000B4C34
		public object CurrentValue { get; protected set; }

		// Token: 0x060026A4 RID: 9892 RVA: 0x000B6A40 File Offset: 0x000B4C40
		public bool Read()
		{
			JsonParser.Token currentToken = this.NextTokenCore();
			this.CurrentToken = currentToken;
			this.lookAheadToken = currentToken;
			if (this.CurrentToken == JsonParser.Token.None)
			{
				this.CurrentValue = null;
				return false;
			}
			switch (this.CurrentToken)
			{
			case JsonParser.Token.Curly_Open:
			case JsonParser.Token.Curly_Close:
			case JsonParser.Token.Squared_Open:
			case JsonParser.Token.Squared_Close:
			case JsonParser.Token.Colon:
			case JsonParser.Token.Comma:
				this.CurrentValue = null;
				this.ConsumeToken();
				break;
			case JsonParser.Token.String:
			case JsonParser.Token.Number:
			case JsonParser.Token.True:
			case JsonParser.Token.False:
			case JsonParser.Token.Null:
				this.CurrentValue = this.ParseValue();
				break;
			}
			return true;
		}

		// Token: 0x04001BDB RID: 7131
		private readonly string json;

		// Token: 0x04001BDC RID: 7132
		private readonly StringBuilder s = new StringBuilder();

		// Token: 0x04001BDD RID: 7133
		public JsonParser.Token lookAheadToken = JsonParser.Token.None;

		// Token: 0x04001BDE RID: 7134
		private int index;

		// Token: 0x0200049B RID: 1179
		public enum Token
		{
			// Token: 0x04001BE2 RID: 7138
			None = -1,
			// Token: 0x04001BE3 RID: 7139
			Curly_Open,
			// Token: 0x04001BE4 RID: 7140
			Curly_Close,
			// Token: 0x04001BE5 RID: 7141
			Squared_Open,
			// Token: 0x04001BE6 RID: 7142
			Squared_Close,
			// Token: 0x04001BE7 RID: 7143
			Colon,
			// Token: 0x04001BE8 RID: 7144
			Comma,
			// Token: 0x04001BE9 RID: 7145
			String,
			// Token: 0x04001BEA RID: 7146
			Number,
			// Token: 0x04001BEB RID: 7147
			True,
			// Token: 0x04001BEC RID: 7148
			False,
			// Token: 0x04001BED RID: 7149
			Null
		}
	}
}
