using System;
using Google.Developers;

namespace Com.Google.Android.Gms.Games.Stats
{
	// Token: 0x0200012A RID: 298
	public class PlayerStatsObject : JavaObjWrapper, PlayerStats
	{
		// Token: 0x06000A52 RID: 2642 RVA: 0x00027038 File Offset: 0x00025238
		public PlayerStatsObject(IntPtr ptr) : base(ptr)
		{
		}

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x06000A53 RID: 2643 RVA: 0x00027044 File Offset: 0x00025244
		public static float UNSET_VALUE
		{
			get
			{
				return JavaObjWrapper.GetStaticFloatField("com/google/android/gms/games/stats/PlayerStats", "UNSET_VALUE");
			}
		}

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x06000A54 RID: 2644 RVA: 0x00027058 File Offset: 0x00025258
		public static int CONTENTS_FILE_DESCRIPTOR
		{
			get
			{
				return JavaObjWrapper.GetStaticIntField("com/google/android/gms/games/stats/PlayerStats", "CONTENTS_FILE_DESCRIPTOR");
			}
		}

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x06000A55 RID: 2645 RVA: 0x0002706C File Offset: 0x0002526C
		public static int PARCELABLE_WRITE_RETURN_VALUE
		{
			get
			{
				return JavaObjWrapper.GetStaticIntField("com/google/android/gms/games/stats/PlayerStats", "PARCELABLE_WRITE_RETURN_VALUE");
			}
		}

		// Token: 0x06000A56 RID: 2646 RVA: 0x00027080 File Offset: 0x00025280
		public float getAverageSessionLength()
		{
			return base.InvokeCall<float>("getAverageSessionLength", "()F", new object[0]);
		}

		// Token: 0x06000A57 RID: 2647 RVA: 0x00027098 File Offset: 0x00025298
		public float getChurnProbability()
		{
			return base.InvokeCall<float>("getChurnProbability", "()F", new object[0]);
		}

		// Token: 0x06000A58 RID: 2648 RVA: 0x000270B0 File Offset: 0x000252B0
		public int getDaysSinceLastPlayed()
		{
			return base.InvokeCall<int>("getDaysSinceLastPlayed", "()I", new object[0]);
		}

		// Token: 0x06000A59 RID: 2649 RVA: 0x000270C8 File Offset: 0x000252C8
		public int getNumberOfPurchases()
		{
			return base.InvokeCall<int>("getNumberOfPurchases", "()I", new object[0]);
		}

		// Token: 0x06000A5A RID: 2650 RVA: 0x000270E0 File Offset: 0x000252E0
		public int getNumberOfSessions()
		{
			return base.InvokeCall<int>("getNumberOfSessions", "()I", new object[0]);
		}

		// Token: 0x06000A5B RID: 2651 RVA: 0x000270F8 File Offset: 0x000252F8
		public float getSessionPercentile()
		{
			return base.InvokeCall<float>("getSessionPercentile", "()F", new object[0]);
		}

		// Token: 0x06000A5C RID: 2652 RVA: 0x00027110 File Offset: 0x00025310
		public float getSpendPercentile()
		{
			return base.InvokeCall<float>("getSpendPercentile", "()F", new object[0]);
		}

		// Token: 0x040007EA RID: 2026
		private const string CLASS_NAME = "com/google/android/gms/games/stats/PlayerStats";
	}
}
