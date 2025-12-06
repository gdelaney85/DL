using System;
using GooglePlayGames.BasicApi;
using GooglePlayGames.Native.PInvoke;

namespace GooglePlayGames
{
	// Token: 0x0200012E RID: 302
	internal interface IClientImpl
	{
		// Token: 0x06000A61 RID: 2657
		PlatformConfiguration CreatePlatformConfiguration();

		// Token: 0x06000A62 RID: 2658
		TokenClient CreateTokenClient(bool reset);

		// Token: 0x06000A63 RID: 2659
		void GetPlayerStats(IntPtr apiClient, Action<CommonStatusCodes, PlayGamesLocalUser.PlayerStats> callback);
	}
}
