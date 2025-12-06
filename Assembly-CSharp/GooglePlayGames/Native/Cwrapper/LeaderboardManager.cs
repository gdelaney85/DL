using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper
{
	// Token: 0x02000145 RID: 325
	internal static class LeaderboardManager
	{
		// Token: 0x06000AC4 RID: 2756
		[DllImport("gpg")]
		internal static extern void LeaderboardManager_FetchAll(HandleRef self, Types.DataSource data_source, LeaderboardManager.FetchAllCallback callback, IntPtr callback_arg);

		// Token: 0x06000AC5 RID: 2757
		[DllImport("gpg")]
		internal static extern void LeaderboardManager_FetchScoreSummary(HandleRef self, Types.DataSource data_source, string leaderboard_id, Types.LeaderboardTimeSpan time_span, Types.LeaderboardCollection collection, LeaderboardManager.FetchScoreSummaryCallback callback, IntPtr callback_arg);

		// Token: 0x06000AC6 RID: 2758
		[DllImport("gpg")]
		internal static extern IntPtr LeaderboardManager_ScorePageToken(HandleRef self, string leaderboard_id, Types.LeaderboardStart start, Types.LeaderboardTimeSpan time_span, Types.LeaderboardCollection collection);

		// Token: 0x06000AC7 RID: 2759
		[DllImport("gpg")]
		internal static extern void LeaderboardManager_ShowAllUI(HandleRef self, LeaderboardManager.ShowAllUICallback callback, IntPtr callback_arg);

		// Token: 0x06000AC8 RID: 2760
		[DllImport("gpg")]
		internal static extern void LeaderboardManager_FetchScorePage(HandleRef self, Types.DataSource data_source, IntPtr token, uint max_results, LeaderboardManager.FetchScorePageCallback callback, IntPtr callback_arg);

		// Token: 0x06000AC9 RID: 2761
		[DllImport("gpg")]
		internal static extern void LeaderboardManager_FetchAllScoreSummaries(HandleRef self, Types.DataSource data_source, string leaderboard_id, LeaderboardManager.FetchAllScoreSummariesCallback callback, IntPtr callback_arg);

		// Token: 0x06000ACA RID: 2762
		[DllImport("gpg")]
		internal static extern void LeaderboardManager_ShowUI(HandleRef self, string leaderboard_id, Types.LeaderboardTimeSpan time_span, LeaderboardManager.ShowUICallback callback, IntPtr callback_arg);

		// Token: 0x06000ACB RID: 2763
		[DllImport("gpg")]
		internal static extern void LeaderboardManager_Fetch(HandleRef self, Types.DataSource data_source, string leaderboard_id, LeaderboardManager.FetchCallback callback, IntPtr callback_arg);

		// Token: 0x06000ACC RID: 2764
		[DllImport("gpg")]
		internal static extern void LeaderboardManager_SubmitScore(HandleRef self, string leaderboard_id, ulong score, string metadata);

		// Token: 0x06000ACD RID: 2765
		[DllImport("gpg")]
		internal static extern void LeaderboardManager_FetchResponse_Dispose(HandleRef self);

		// Token: 0x06000ACE RID: 2766
		[DllImport("gpg")]
		internal static extern CommonErrorStatus.ResponseStatus LeaderboardManager_FetchResponse_GetStatus(HandleRef self);

		// Token: 0x06000ACF RID: 2767
		[DllImport("gpg")]
		internal static extern IntPtr LeaderboardManager_FetchResponse_GetData(HandleRef self);

		// Token: 0x06000AD0 RID: 2768
		[DllImport("gpg")]
		internal static extern void LeaderboardManager_FetchAllResponse_Dispose(HandleRef self);

		// Token: 0x06000AD1 RID: 2769
		[DllImport("gpg")]
		internal static extern CommonErrorStatus.ResponseStatus LeaderboardManager_FetchAllResponse_GetStatus(HandleRef self);

		// Token: 0x06000AD2 RID: 2770
		[DllImport("gpg")]
		internal static extern UIntPtr LeaderboardManager_FetchAllResponse_GetData_Length(HandleRef self);

		// Token: 0x06000AD3 RID: 2771
		[DllImport("gpg")]
		internal static extern IntPtr LeaderboardManager_FetchAllResponse_GetData_GetElement(HandleRef self, UIntPtr index);

		// Token: 0x06000AD4 RID: 2772
		[DllImport("gpg")]
		internal static extern void LeaderboardManager_FetchScorePageResponse_Dispose(HandleRef self);

		// Token: 0x06000AD5 RID: 2773
		[DllImport("gpg")]
		internal static extern CommonErrorStatus.ResponseStatus LeaderboardManager_FetchScorePageResponse_GetStatus(HandleRef self);

		// Token: 0x06000AD6 RID: 2774
		[DllImport("gpg")]
		internal static extern IntPtr LeaderboardManager_FetchScorePageResponse_GetData(HandleRef self);

		// Token: 0x06000AD7 RID: 2775
		[DllImport("gpg")]
		internal static extern void LeaderboardManager_FetchScoreSummaryResponse_Dispose(HandleRef self);

		// Token: 0x06000AD8 RID: 2776
		[DllImport("gpg")]
		internal static extern CommonErrorStatus.ResponseStatus LeaderboardManager_FetchScoreSummaryResponse_GetStatus(HandleRef self);

		// Token: 0x06000AD9 RID: 2777
		[DllImport("gpg")]
		internal static extern IntPtr LeaderboardManager_FetchScoreSummaryResponse_GetData(HandleRef self);

		// Token: 0x06000ADA RID: 2778
		[DllImport("gpg")]
		internal static extern void LeaderboardManager_FetchAllScoreSummariesResponse_Dispose(HandleRef self);

		// Token: 0x06000ADB RID: 2779
		[DllImport("gpg")]
		internal static extern CommonErrorStatus.ResponseStatus LeaderboardManager_FetchAllScoreSummariesResponse_GetStatus(HandleRef self);

		// Token: 0x06000ADC RID: 2780
		[DllImport("gpg")]
		internal static extern UIntPtr LeaderboardManager_FetchAllScoreSummariesResponse_GetData_Length(HandleRef self);

		// Token: 0x06000ADD RID: 2781
		[DllImport("gpg")]
		internal static extern IntPtr LeaderboardManager_FetchAllScoreSummariesResponse_GetData_GetElement(HandleRef self, UIntPtr index);

		// Token: 0x02000DEC RID: 3564
		// (Invoke) Token: 0x06006D6E RID: 28014
		internal delegate void FetchCallback(IntPtr arg0, IntPtr arg1);

		// Token: 0x02000DED RID: 3565
		// (Invoke) Token: 0x06006D72 RID: 28018
		internal delegate void FetchAllCallback(IntPtr arg0, IntPtr arg1);

		// Token: 0x02000DEE RID: 3566
		// (Invoke) Token: 0x06006D76 RID: 28022
		internal delegate void FetchScorePageCallback(IntPtr arg0, IntPtr arg1);

		// Token: 0x02000DEF RID: 3567
		// (Invoke) Token: 0x06006D7A RID: 28026
		internal delegate void FetchScoreSummaryCallback(IntPtr arg0, IntPtr arg1);

		// Token: 0x02000DF0 RID: 3568
		// (Invoke) Token: 0x06006D7E RID: 28030
		internal delegate void FetchAllScoreSummariesCallback(IntPtr arg0, IntPtr arg1);

		// Token: 0x02000DF1 RID: 3569
		// (Invoke) Token: 0x06006D82 RID: 28034
		internal delegate void ShowAllUICallback(CommonErrorStatus.UIStatus arg0, IntPtr arg1);

		// Token: 0x02000DF2 RID: 3570
		// (Invoke) Token: 0x06006D86 RID: 28038
		internal delegate void ShowUICallback(CommonErrorStatus.UIStatus arg0, IntPtr arg1);
	}
}
