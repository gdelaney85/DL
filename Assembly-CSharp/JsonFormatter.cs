using System;
using System.Collections.Generic;
using System.Text;

// Token: 0x020001F4 RID: 500
public class JsonFormatter
{
	// Token: 0x06001055 RID: 4181 RVA: 0x00031E94 File Offset: 0x00030094
	private static void BuildIndents(int indents, StringBuilder output)
	{
		for (indents = indents; indents > 0; indents--)
		{
			output.Append("    ");
		}
	}

	// Token: 0x06001056 RID: 4182 RVA: 0x00031EC4 File Offset: 0x000300C4
	private static bool InString()
	{
		return JsonFormatter.inDoubleString || JsonFormatter.inSingleString;
	}

	// Token: 0x06001057 RID: 4183 RVA: 0x00031ED8 File Offset: 0x000300D8
	public static string PrettyPrint(string input)
	{
		JsonFormatter.inDoubleString = false;
		JsonFormatter.inSingleString = false;
		JsonFormatter.inVariableAssignment = false;
		JsonFormatter.prevChar = '\0';
		JsonFormatter.context.Clear();
		StringBuilder stringBuilder = new StringBuilder(input.Length * 2);
		foreach (char c in input)
		{
			char c2 = c;
			switch (c2)
			{
			case ':':
				if (!JsonFormatter.InString())
				{
					JsonFormatter.inVariableAssignment = true;
					stringBuilder.Append(" ");
					stringBuilder.Append(c);
					stringBuilder.Append(" ");
				}
				else
				{
					stringBuilder.Append(c);
				}
				break;
			default:
				switch (c2)
				{
				case ' ':
					if (JsonFormatter.InString())
					{
						stringBuilder.Append(c);
					}
					break;
				default:
					switch (c2)
					{
					case '[':
						break;
					default:
						switch (c2)
						{
						case '{':
							break;
						default:
							if (c2 == '\'')
							{
								if (!JsonFormatter.inDoubleString && JsonFormatter.prevChar != '\\')
								{
									JsonFormatter.inSingleString = !JsonFormatter.inSingleString;
								}
								stringBuilder.Append(c);
								goto IL_2A6;
							}
							if (c2 != ',')
							{
								stringBuilder.Append(c);
								goto IL_2A6;
							}
							stringBuilder.Append(c);
							if (!JsonFormatter.InString())
							{
								JsonFormatter.BuildIndents(JsonFormatter.context.Count, stringBuilder);
								stringBuilder.Append(JsonFormatter.NewLine);
								JsonFormatter.BuildIndents(JsonFormatter.context.Count, stringBuilder);
								JsonFormatter.inVariableAssignment = false;
							}
							goto IL_2A6;
						case '}':
							goto IL_13F;
						}
						break;
					case ']':
						goto IL_13F;
					}
					if (!JsonFormatter.InString())
					{
						if (JsonFormatter.inVariableAssignment || (JsonFormatter.context.Count > 0 && JsonFormatter.context.Peek() != JsonFormatter.JsonContextType.Array))
						{
							stringBuilder.Append(JsonFormatter.NewLine);
							JsonFormatter.BuildIndents(JsonFormatter.context.Count, stringBuilder);
						}
						stringBuilder.Append(c);
						JsonFormatter.context.Push(JsonFormatter.JsonContextType.Object);
						stringBuilder.Append(JsonFormatter.NewLine);
						JsonFormatter.BuildIndents(JsonFormatter.context.Count, stringBuilder);
					}
					else
					{
						stringBuilder.Append(c);
					}
					break;
					IL_13F:
					if (!JsonFormatter.InString())
					{
						stringBuilder.Append(JsonFormatter.NewLine);
						JsonFormatter.context.Pop();
						JsonFormatter.BuildIndents(JsonFormatter.context.Count, stringBuilder);
						stringBuilder.Append(c);
					}
					else
					{
						stringBuilder.Append(c);
					}
					break;
				case '"':
					if (!JsonFormatter.inSingleString && JsonFormatter.prevChar != '\\')
					{
						JsonFormatter.inDoubleString = !JsonFormatter.inDoubleString;
					}
					stringBuilder.Append(c);
					break;
				}
				break;
			case '=':
				stringBuilder.Append(c);
				break;
			}
			IL_2A6:
			JsonFormatter.prevChar = c;
		}
		return stringBuilder.ToString();
	}

	// Token: 0x04000956 RID: 2390
	private const string Space = " ";

	// Token: 0x04000957 RID: 2391
	private const int DefaultIndent = 0;

	// Token: 0x04000958 RID: 2392
	private const string Indent = "    ";

	// Token: 0x04000959 RID: 2393
	private static readonly string NewLine = "\n";

	// Token: 0x0400095A RID: 2394
	private static bool inDoubleString = false;

	// Token: 0x0400095B RID: 2395
	private static bool inSingleString = false;

	// Token: 0x0400095C RID: 2396
	private static bool inVariableAssignment = false;

	// Token: 0x0400095D RID: 2397
	private static char prevChar = '\0';

	// Token: 0x0400095E RID: 2398
	private static Stack<JsonFormatter.JsonContextType> context = new Stack<JsonFormatter.JsonContextType>();

	// Token: 0x020001F5 RID: 501
	private enum JsonContextType
	{
		// Token: 0x04000960 RID: 2400
		Object,
		// Token: 0x04000961 RID: 2401
		Array
	}
}
