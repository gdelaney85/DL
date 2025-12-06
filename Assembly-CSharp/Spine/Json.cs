using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace Spine
{
	// Token: 0x020003FC RID: 1020
	public static class Json
	{
		// Token: 0x060021CA RID: 8650 RVA: 0x0009CA34 File Offset: 0x0009AC34
		public static object Deserialize(TextReader json)
		{
			if (json == null)
			{
				return null;
			}
			return Json.Parser.Parse(json);
		}

		// Token: 0x060021CB RID: 8651 RVA: 0x0009CA44 File Offset: 0x0009AC44
		public static string Serialize(object obj)
		{
			return Json.Serializer.Serialize(obj);
		}

		// Token: 0x020003FD RID: 1021
		private sealed class Parser : IDisposable
		{
			// Token: 0x060021CC RID: 8652 RVA: 0x0009CA4C File Offset: 0x0009AC4C
			private Parser(TextReader reader)
			{
				this.json = reader;
			}

			// Token: 0x060021CD RID: 8653 RVA: 0x0009CA5C File Offset: 0x0009AC5C
			public static object Parse(TextReader reader)
			{
				object result;
				using (Json.Parser parser = new Json.Parser(reader))
				{
					result = parser.ParseValue();
				}
				return result;
			}

			// Token: 0x060021CE RID: 8654 RVA: 0x0009CAAC File Offset: 0x0009ACAC
			public void Dispose()
			{
				this.json.Dispose();
				this.json = null;
			}

			// Token: 0x060021CF RID: 8655 RVA: 0x0009CAC0 File Offset: 0x0009ACC0
			private Dictionary<string, object> ParseObject()
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				this.json.Read();
				for (;;)
				{
					Json.Parser.TOKEN nextToken = this.NextToken;
					switch (nextToken)
					{
					case Json.Parser.TOKEN.NONE:
						goto IL_37;
					default:
						if (nextToken != Json.Parser.TOKEN.COMMA)
						{
							string text = this.ParseString();
							if (text == null)
							{
								goto Block_2;
							}
							if (this.NextToken != Json.Parser.TOKEN.COLON)
							{
								goto Block_3;
							}
							this.json.Read();
							dictionary[text] = this.ParseValue();
						}
						break;
					case Json.Parser.TOKEN.CURLY_CLOSE:
						return dictionary;
					}
				}
				IL_37:
				return null;
				Block_2:
				return null;
				Block_3:
				return null;
			}

			// Token: 0x060021D0 RID: 8656 RVA: 0x0009CB4C File Offset: 0x0009AD4C
			private List<object> ParseArray()
			{
				List<object> list = new List<object>();
				this.json.Read();
				bool flag = true;
				while (flag)
				{
					Json.Parser.TOKEN nextToken = this.NextToken;
					Json.Parser.TOKEN token = nextToken;
					switch (token)
					{
					case Json.Parser.TOKEN.SQUARED_CLOSE:
						flag = false;
						break;
					default:
					{
						if (token == Json.Parser.TOKEN.NONE)
						{
							return null;
						}
						object item = this.ParseByToken(nextToken);
						list.Add(item);
						break;
					}
					case Json.Parser.TOKEN.COMMA:
						break;
					}
				}
				return list;
			}

			// Token: 0x060021D1 RID: 8657 RVA: 0x0009CBC8 File Offset: 0x0009ADC8
			private object ParseValue()
			{
				Json.Parser.TOKEN nextToken = this.NextToken;
				return this.ParseByToken(nextToken);
			}

			// Token: 0x060021D2 RID: 8658 RVA: 0x0009CBE4 File Offset: 0x0009ADE4
			private object ParseByToken(Json.Parser.TOKEN token)
			{
				switch (token)
				{
				case Json.Parser.TOKEN.CURLY_OPEN:
					return this.ParseObject();
				case Json.Parser.TOKEN.SQUARED_OPEN:
					return this.ParseArray();
				case Json.Parser.TOKEN.STRING:
					return this.ParseString();
				case Json.Parser.TOKEN.NUMBER:
					return this.ParseNumber();
				case Json.Parser.TOKEN.TRUE:
					return true;
				case Json.Parser.TOKEN.FALSE:
					return false;
				case Json.Parser.TOKEN.NULL:
					return null;
				}
				return null;
			}

			// Token: 0x060021D3 RID: 8659 RVA: 0x0009CC5C File Offset: 0x0009AE5C
			private string ParseString()
			{
				StringBuilder stringBuilder = new StringBuilder();
				this.json.Read();
				bool flag = true;
				while (flag)
				{
					if (this.json.Peek() == -1)
					{
						break;
					}
					char nextChar = this.NextChar;
					char c = nextChar;
					if (c != '"')
					{
						if (c != '\\')
						{
							stringBuilder.Append(nextChar);
						}
						else if (this.json.Peek() == -1)
						{
							flag = false;
						}
						else
						{
							nextChar = this.NextChar;
							char c2 = nextChar;
							switch (c2)
							{
							case 'n':
								stringBuilder.Append('\n');
								break;
							default:
								if (c2 != '"' && c2 != '/' && c2 != '\\')
								{
									if (c2 != 'b')
									{
										if (c2 == 'f')
										{
											stringBuilder.Append('\f');
										}
									}
									else
									{
										stringBuilder.Append('\b');
									}
								}
								else
								{
									stringBuilder.Append(nextChar);
								}
								break;
							case 'r':
								stringBuilder.Append('\r');
								break;
							case 't':
								stringBuilder.Append('\t');
								break;
							case 'u':
							{
								StringBuilder stringBuilder2 = new StringBuilder();
								for (int i = 0; i < 4; i++)
								{
									stringBuilder2.Append(this.NextChar);
								}
								stringBuilder.Append((char)Convert.ToInt32(stringBuilder2.ToString(), 16));
								break;
							}
							}
						}
					}
					else
					{
						flag = false;
					}
				}
				return stringBuilder.ToString();
			}

			// Token: 0x060021D4 RID: 8660 RVA: 0x0009CDF4 File Offset: 0x0009AFF4
			private object ParseNumber()
			{
				string nextWord = this.NextWord;
				float num;
				float.TryParse(nextWord, NumberStyles.Float, CultureInfo.InvariantCulture, out num);
				return num;
			}

			// Token: 0x060021D5 RID: 8661 RVA: 0x0009CE24 File Offset: 0x0009B024
			private void EatWhitespace()
			{
				while (" \t\n\r".IndexOf(this.PeekChar) != -1)
				{
					this.json.Read();
					if (this.json.Peek() == -1)
					{
						break;
					}
				}
			}

			// Token: 0x17000539 RID: 1337
			// (get) Token: 0x060021D6 RID: 8662 RVA: 0x0009CE70 File Offset: 0x0009B070
			private char PeekChar
			{
				get
				{
					return Convert.ToChar(this.json.Peek());
				}
			}

			// Token: 0x1700053A RID: 1338
			// (get) Token: 0x060021D7 RID: 8663 RVA: 0x0009CE84 File Offset: 0x0009B084
			private char NextChar
			{
				get
				{
					return Convert.ToChar(this.json.Read());
				}
			}

			// Token: 0x1700053B RID: 1339
			// (get) Token: 0x060021D8 RID: 8664 RVA: 0x0009CE98 File Offset: 0x0009B098
			private string NextWord
			{
				get
				{
					StringBuilder stringBuilder = new StringBuilder();
					while (" \t\n\r{}[],:\"".IndexOf(this.PeekChar) == -1)
					{
						stringBuilder.Append(this.NextChar);
						if (this.json.Peek() == -1)
						{
							break;
						}
					}
					return stringBuilder.ToString();
				}
			}

			// Token: 0x1700053C RID: 1340
			// (get) Token: 0x060021D9 RID: 8665 RVA: 0x0009CEF0 File Offset: 0x0009B0F0
			private Json.Parser.TOKEN NextToken
			{
				get
				{
					this.EatWhitespace();
					if (this.json.Peek() == -1)
					{
						return Json.Parser.TOKEN.NONE;
					}
					char peekChar = this.PeekChar;
					char c = peekChar;
					switch (c)
					{
					case '"':
						return Json.Parser.TOKEN.STRING;
					default:
						switch (c)
						{
						case '[':
							return Json.Parser.TOKEN.SQUARED_OPEN;
						default:
						{
							switch (c)
							{
							case '{':
								return Json.Parser.TOKEN.CURLY_OPEN;
							case '}':
								this.json.Read();
								return Json.Parser.TOKEN.CURLY_CLOSE;
							}
							string nextWord = this.NextWord;
							string text = nextWord;
							switch (text)
							{
							case "false":
								return Json.Parser.TOKEN.FALSE;
							case "true":
								return Json.Parser.TOKEN.TRUE;
							case "null":
								return Json.Parser.TOKEN.NULL;
							}
							return Json.Parser.TOKEN.NONE;
						}
						case ']':
							this.json.Read();
							return Json.Parser.TOKEN.SQUARED_CLOSE;
						}
						break;
					case ',':
						this.json.Read();
						return Json.Parser.TOKEN.COMMA;
					case '-':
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
						return Json.Parser.TOKEN.NUMBER;
					case ':':
						return Json.Parser.TOKEN.COLON;
					}
				}
			}

			// Token: 0x0400196A RID: 6506
			private const string WHITE_SPACE = " \t\n\r";

			// Token: 0x0400196B RID: 6507
			private const string WORD_BREAK = " \t\n\r{}[],:\"";

			// Token: 0x0400196C RID: 6508
			private TextReader json;

			// Token: 0x020003FE RID: 1022
			private enum TOKEN
			{
				// Token: 0x0400196F RID: 6511
				NONE,
				// Token: 0x04001970 RID: 6512
				CURLY_OPEN,
				// Token: 0x04001971 RID: 6513
				CURLY_CLOSE,
				// Token: 0x04001972 RID: 6514
				SQUARED_OPEN,
				// Token: 0x04001973 RID: 6515
				SQUARED_CLOSE,
				// Token: 0x04001974 RID: 6516
				COLON,
				// Token: 0x04001975 RID: 6517
				COMMA,
				// Token: 0x04001976 RID: 6518
				STRING,
				// Token: 0x04001977 RID: 6519
				NUMBER,
				// Token: 0x04001978 RID: 6520
				TRUE,
				// Token: 0x04001979 RID: 6521
				FALSE,
				// Token: 0x0400197A RID: 6522
				NULL
			}
		}

		// Token: 0x020003FF RID: 1023
		private sealed class Serializer
		{
			// Token: 0x060021DA RID: 8666 RVA: 0x0009D074 File Offset: 0x0009B274
			private Serializer()
			{
				this.builder = new StringBuilder();
			}

			// Token: 0x060021DB RID: 8667 RVA: 0x0009D088 File Offset: 0x0009B288
			public static string Serialize(object obj)
			{
				Json.Serializer serializer = new Json.Serializer();
				serializer.SerializeValue(obj);
				return serializer.builder.ToString();
			}

			// Token: 0x060021DC RID: 8668 RVA: 0x0009D0B0 File Offset: 0x0009B2B0
			private void SerializeValue(object value)
			{
				string str;
				IList anArray;
				IDictionary obj;
				if (value == null)
				{
					this.builder.Append("null");
				}
				else if ((str = (value as string)) != null)
				{
					this.SerializeString(str);
				}
				else if (value is bool)
				{
					this.builder.Append(value.ToString().ToLower());
				}
				else if ((anArray = (value as IList)) != null)
				{
					this.SerializeArray(anArray);
				}
				else if ((obj = (value as IDictionary)) != null)
				{
					this.SerializeObject(obj);
				}
				else if (value is char)
				{
					this.SerializeString(value.ToString());
				}
				else
				{
					this.SerializeOther(value);
				}
			}

			// Token: 0x060021DD RID: 8669 RVA: 0x0009D170 File Offset: 0x0009B370
			private void SerializeObject(IDictionary obj)
			{
				bool flag = true;
				this.builder.Append('{');
				foreach (object obj2 in obj.Keys)
				{
					if (!flag)
					{
						this.builder.Append(',');
					}
					this.SerializeString(obj2.ToString());
					this.builder.Append(':');
					this.SerializeValue(obj[obj2]);
					flag = false;
				}
				this.builder.Append('}');
			}

			// Token: 0x060021DE RID: 8670 RVA: 0x0009D230 File Offset: 0x0009B430
			private void SerializeArray(IList anArray)
			{
				this.builder.Append('[');
				bool flag = true;
				foreach (object value in anArray)
				{
					if (!flag)
					{
						this.builder.Append(',');
					}
					this.SerializeValue(value);
					flag = false;
				}
				this.builder.Append(']');
			}

			// Token: 0x060021DF RID: 8671 RVA: 0x0009D2CC File Offset: 0x0009B4CC
			private void SerializeString(string str)
			{
				this.builder.Append('"');
				char[] array = str.ToCharArray();
				foreach (char c in array)
				{
					char c2 = c;
					switch (c2)
					{
					case '\b':
						this.builder.Append("\\b");
						break;
					case '\t':
						this.builder.Append("\\t");
						break;
					case '\n':
						this.builder.Append("\\n");
						break;
					default:
						if (c2 != '"')
						{
							if (c2 != '\\')
							{
								int num = Convert.ToInt32(c);
								if (num >= 32 && num <= 126)
								{
									this.builder.Append(c);
								}
								else
								{
									this.builder.Append("\\u" + Convert.ToString(num, 16).PadLeft(4, '0'));
								}
							}
							else
							{
								this.builder.Append("\\\\");
							}
						}
						else
						{
							this.builder.Append("\\\"");
						}
						break;
					case '\f':
						this.builder.Append("\\f");
						break;
					case '\r':
						this.builder.Append("\\r");
						break;
					}
				}
				this.builder.Append('"');
			}

			// Token: 0x060021E0 RID: 8672 RVA: 0x0009D444 File Offset: 0x0009B644
			private void SerializeOther(object value)
			{
				if (value is float || value is int || value is uint || value is long || value is float || value is sbyte || value is byte || value is short || value is ushort || value is ulong || value is decimal)
				{
					this.builder.Append(value.ToString());
				}
				else
				{
					this.SerializeString(value.ToString());
				}
			}

			// Token: 0x0400197B RID: 6523
			private StringBuilder builder;
		}
	}
}
