using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper
{
	// Token: 0x02000132 RID: 306
	internal static class AchievementManager
	{
		// Token: 0x06000A7B RID: 2683
		[DllImport("gpg")]
		internal static extern void AchievementManager_FetchAll(HandleRef self, Types.DataSource data_source, AchievementManager.FetchAllCallback callback, IntPtr callback_arg);

		// Token: 0x06000A7C RID: 2684
		[DllImport("gpg")]
		internal static extern void AchievementManager_Reveal(HandleRef self, string achievement_id);

		// Token: 0x06000A7D RID: 2685
		[DllImport("gpg")]
		internal static extern void AchievementManager_Unlock(HandleRef self, string achievement_id);

		// Token: 0x06000A7E RID: 2686
		[DllImport("gpg")]
		internal static extern void AchievementManager_ShowAllUI(HandleRef self, AchievementManager.ShowAllUICallback callback, IntPtr callback_arg);

		// Token: 0x06000A7F RID: 2687
		[DllImport("gpg")]
		internal static extern void AchievementManager_SetStepsAtLeast(HandleRef self, string achievement_id, uint steps);

		// Token: 0x06000A80 RID: 2688
		[DllImport("gpg")]
		internal static extern void AchievementManager_Increment(HandleRef self, string achievement_id, uint steps);

		// Token: 0x06000A81 RID: 2689
		[DllImport("gpg")]
		internal static extern void AchievementManager_Fetch(HandleRef self, Types.DataSource data_source, string achievement_id, AchievementManager.FetchCallback callback, IntPtr callback_arg);

		// Token: 0x06000A82 RID: 2690
		[DllImport("gpg")]
		internal static extern void AchievementManager_FetchAllResponse_Dispose(HandleRef self);

		// Token: 0x06000A83 RID: 2691
		[DllImport("gpg")]
		internal static extern CommonErrorStatus.ResponseStatus AchievementManager_FetchAllResponse_GetStatus(HandleRef self);

		// Token: 0x06000A84 RID: 2692
		[DllImport("gpg")]
		internal static extern UIntPtr AchievementManager_FetchAllResponse_GetData_Length(HandleRef self);

		// Token: 0x06000A85 RID: 2693
		[DllImport("gpg")]
		internal static extern IntPtr AchievementManager_FetchAllResponse_GetData_GetElement(HandleRef self, UIntPtr index);

		// Token: 0x06000A86 RID: 2694
		[DllImport("gpg")]
		internal static extern void AchievementManager_FetchResponse_Dispose(HandleRef self);

		// Token: 0x06000A87 RID: 2695
		[DllImport("gpg")]
		internal static extern CommonErrorStatus.ResponseStatus AchievementManager_FetchResponse_GetStatus(HandleRef self);

		// Token: 0x06000A88 RID: 2696
		[DllImport("gpg")]
		internal static extern IntPtr AchievementManager_FetchResponse_GetData(HandleRef self);

		// Token: 0x02000DDB RID: 3547
		// (Invoke) Token: 0x06006D2A RID: 27946
		internal delegate void FetchAllCallback(IntPtr arg0, IntPtr arg1);

		// Token: 0x02000DDC RID: 3548
		// (Invoke) Token: 0x06006D2E RID: 27950
		internal delegate void FetchCallback(IntPtr arg0, IntPtr arg1);

		// Token: 0x02000DDD RID: 3549
		// (Invoke) Token: 0x06006D32 RID: 27954
		internal delegate void ShowAllUICallback(CommonErrorStatus.UIStatus arg0, IntPtr arg1);
	}
}
