using System;

namespace DarkTonic.MasterAudio
{
	// Token: 0x02000265 RID: 613
	public static class UtilStrings
	{
		// Token: 0x06001343 RID: 4931 RVA: 0x00044C3C File Offset: 0x00042E3C
		public static string TrimSpace(string untrimmed)
		{
			if (string.IsNullOrEmpty(untrimmed))
			{
				return string.Empty;
			}
			return untrimmed.Trim();
		}

		// Token: 0x06001344 RID: 4932 RVA: 0x00044C58 File Offset: 0x00042E58
		public static string ReplaceUnsafeChars(string source)
		{
			source = source.Replace("'", "&apos;");
			source = source.Replace("\"", "&quot;");
			source = source.Replace("&", "&amp;");
			return source;
		}
	}
}
