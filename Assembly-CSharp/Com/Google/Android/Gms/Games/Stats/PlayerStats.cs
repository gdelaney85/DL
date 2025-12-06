using System;

namespace Com.Google.Android.Gms.Games.Stats
{
	// Token: 0x02000129 RID: 297
	public interface PlayerStats
	{
		// Token: 0x06000A4B RID: 2635
		float getAverageSessionLength();

		// Token: 0x06000A4C RID: 2636
		float getChurnProbability();

		// Token: 0x06000A4D RID: 2637
		int getDaysSinceLastPlayed();

		// Token: 0x06000A4E RID: 2638
		int getNumberOfPurchases();

		// Token: 0x06000A4F RID: 2639
		int getNumberOfSessions();

		// Token: 0x06000A50 RID: 2640
		float getSessionPercentile();

		// Token: 0x06000A51 RID: 2641
		float getSpendPercentile();
	}
}
