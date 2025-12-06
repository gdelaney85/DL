using System;
using Com.Google.Android.Gms.Common.Api;
using Google.Developers;

namespace Com.Google.Android.Gms.Games.Stats
{
	// Token: 0x02000128 RID: 296
	public class Stats_LoadPlayerStatsResultObject : JavaObjWrapper, Result, Stats_LoadPlayerStatsResult
	{
		// Token: 0x06000A48 RID: 2632 RVA: 0x00026FD4 File Offset: 0x000251D4
		public Stats_LoadPlayerStatsResultObject(IntPtr ptr) : base(ptr)
		{
		}

		// Token: 0x06000A49 RID: 2633 RVA: 0x00026FE0 File Offset: 0x000251E0
		public PlayerStats getPlayerStats()
		{
			IntPtr ptr = base.InvokeCall<IntPtr>("getPlayerStats", "()Lcom/google/android/gms/games/stats/PlayerStats;", new object[0]);
			return new PlayerStatsObject(ptr);
		}

		// Token: 0x06000A4A RID: 2634 RVA: 0x0002700C File Offset: 0x0002520C
		public Status getStatus()
		{
			IntPtr ptr = base.InvokeCall<IntPtr>("getStatus", "()Lcom/google/android/gms/common/api/Status;", new object[0]);
			return new Status(ptr);
		}

		// Token: 0x040007E9 RID: 2025
		private const string CLASS_NAME = "com/google/android/gms/games/stats/Stats$LoadPlayerStatsResult";
	}
}
