using System;
using System.Text;

namespace fastJSON
{
	// Token: 0x02000495 RID: 1173
	internal static class Formatter
	{
		// Token: 0x06002666 RID: 9830 RVA: 0x000B488C File Offset: 0x000B2A8C
		public static void AppendIndent(StringBuilder sb, int count)
		{
			while (count > 0)
			{
				sb.Append(Formatter.Indent);
				count--;
			}
		}

		// Token: 0x06002667 RID: 9831 RVA: 0x000B48AC File Offset: 0x000B2AAC
		public static string PrettyPrint(string input)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			int length = input.Length;
			char[] array = input.ToCharArray();
			int i = 0;
			while (i < length)
			{
				char c = array[i];
				if (c == '"')
				{
					bool flag = true;
					while (flag)
					{
						stringBuilder.Append(c);
						c = array[++i];
						if (c == '\\')
						{
							stringBuilder.Append(c);
							c = array[++i];
						}
						else if (c == '"')
						{
							flag = false;
						}
					}
				}
				char c2 = c;
				switch (c2)
				{
				case '[':
					goto IL_C5;
				default:
					switch (c2)
					{
					case '{':
						goto IL_C5;
					default:
						if (c2 != ',')
						{
							if (c2 != ':')
							{
								if (!char.IsWhiteSpace(c))
								{
									stringBuilder.Append(c);
								}
							}
							else
							{
								stringBuilder.Append(" : ");
							}
						}
						else
						{
							stringBuilder.Append(c);
							stringBuilder.AppendLine();
							Formatter.AppendIndent(stringBuilder, num);
						}
						break;
					case '}':
						goto IL_E5;
					}
					break;
				case ']':
					goto IL_E5;
				}
				IL_14C:
				i++;
				continue;
				IL_C5:
				stringBuilder.Append(c);
				stringBuilder.AppendLine();
				Formatter.AppendIndent(stringBuilder, ++num);
				goto IL_14C;
				IL_E5:
				stringBuilder.AppendLine();
				Formatter.AppendIndent(stringBuilder, --num);
				stringBuilder.Append(c);
				goto IL_14C;
			}
			return stringBuilder.ToString();
		}

		// Token: 0x04001BC1 RID: 7105
		public static string Indent = "   ";
	}
}
