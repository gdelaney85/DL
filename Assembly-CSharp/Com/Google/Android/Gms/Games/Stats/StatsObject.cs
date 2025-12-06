using System;
using Com.Google.Android.Gms.Common.Api;
using Google.Developers;

namespace Com.Google.Android.Gms.Games.Stats
{
	// Token: 0x0200012D RID: 301
	public class StatsObject : JavaObjWrapper, Stats
	{
		// Token: 0x06000A5F RID: 2655 RVA: 0x00027128 File Offset: 0x00025328
		public StatsObject(IntPtr ptr) : base(ptr)
		{
		}

		// Token: 0x06000A60 RID: 2656 RVA: 0x00027134 File Offset: 0x00025334
		public PendingResult<Stats_LoadPlayerStatsResultObject> loadPlayerStats(GoogleApiClient arg_GoogleApiClient_1, bool arg_bool_2)
		{
			IntPtr ptr = base.InvokeCall<IntPtr>("loadPlayerStats", "(Lcom/google/android/gms/common/api/GoogleApiClient;Z)Lcom/google/android/gms/common/api/PendingResult;", new object[]
			{
				arg_GoogleApiClient_1,
				arg_bool_2
			});
			return new PendingResult<Stats_LoadPlayerStatsResultObject>(ptr);
		}

		// Token: 0x040007EB RID: 2027
		private const string CLASS_NAME = "com/google/android/gms/games/stats/Stats";
	}
}
