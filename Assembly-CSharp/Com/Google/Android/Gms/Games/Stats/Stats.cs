using System;
using Com.Google.Android.Gms.Common.Api;

namespace Com.Google.Android.Gms.Games.Stats
{
	// Token: 0x0200012B RID: 299
	public interface Stats
	{
		// Token: 0x06000A5D RID: 2653
		PendingResult<Stats_LoadPlayerStatsResultObject> loadPlayerStats(GoogleApiClient arg_GoogleApiClient_1, bool arg_bool_2);
	}
}
