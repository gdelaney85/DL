using System;

namespace GooglePlayGames
{
	// Token: 0x0200010D RID: 269
	public static class GameInfo
	{
		// Token: 0x060008E1 RID: 2273 RVA: 0x00023288 File Offset: 0x00021488
		public static bool ApplicationIdInitialized()
		{
			return !string.IsNullOrEmpty("944446318006") && !"944446318006".Equals(GameInfo.ToEscapedToken("APP_ID"));
		}

		// Token: 0x060008E2 RID: 2274 RVA: 0x000232B4 File Offset: 0x000214B4
		public static bool IosClientIdInitialized()
		{
			return !string.IsNullOrEmpty(string.Empty) && !string.Empty.Equals(GameInfo.ToEscapedToken("IOS_CLIENTID"));
		}

		// Token: 0x060008E3 RID: 2275 RVA: 0x000232E0 File Offset: 0x000214E0
		public static bool WebClientIdInitialized()
		{
			return !string.IsNullOrEmpty(string.Empty) && !string.Empty.Equals(GameInfo.ToEscapedToken("WEB_CLIENTID"));
		}

		// Token: 0x060008E4 RID: 2276 RVA: 0x0002330C File Offset: 0x0002150C
		public static bool NearbyConnectionsInitialized()
		{
			return !string.IsNullOrEmpty(string.Empty) && !string.Empty.Equals(GameInfo.ToEscapedToken("NEARBY_SERVICE_ID"));
		}

		// Token: 0x060008E5 RID: 2277 RVA: 0x00023338 File Offset: 0x00021538
		private static string ToEscapedToken(string token)
		{
			return string.Format("__{0}__", token);
		}

		// Token: 0x0400078A RID: 1930
		private const string UnescapedApplicationId = "APP_ID";

		// Token: 0x0400078B RID: 1931
		private const string UnescapedIosClientId = "IOS_CLIENTID";

		// Token: 0x0400078C RID: 1932
		private const string UnescapedWebClientId = "WEB_CLIENTID";

		// Token: 0x0400078D RID: 1933
		private const string UnescapedNearbyServiceId = "NEARBY_SERVICE_ID";

		// Token: 0x0400078E RID: 1934
		public const string ApplicationId = "944446318006";

		// Token: 0x0400078F RID: 1935
		public const string IosClientId = "";

		// Token: 0x04000790 RID: 1936
		public const string WebClientId = "";

		// Token: 0x04000791 RID: 1937
		public const string NearbyConnectionServiceId = "";
	}
}
