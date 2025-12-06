using System;

namespace SocialPoint.Json
{
	// Token: 0x0200059F RID: 1439
	public static class JsonStreamReaderExtensions
	{
		// Token: 0x06003178 RID: 12664 RVA: 0x000D7B24 File Offset: 0x000D5D24
		public static bool CheckVersion(this JsonStreamReader reader, string key, string version)
		{
			return string.IsNullOrEmpty(version) || ((!(key == "MinClient") || reader.Token == JsonToken.Null || reader.Value.ToString().CompareTo(version) <= 0) && (!(key == "MaxClient") || reader.Token == JsonToken.Null || reader.Value.ToString().CompareTo(version) >= 0));
		}

		// Token: 0x0400227D RID: 8829
		private const string kMinVersionKey = "MinClient";

		// Token: 0x0400227E RID: 8830
		private const string kMaxVersionKey = "MaxClient";
	}
}
