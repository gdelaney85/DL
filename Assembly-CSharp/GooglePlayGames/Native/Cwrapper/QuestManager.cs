using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper
{
	// Token: 0x02000153 RID: 339
	internal static class QuestManager
	{
		// Token: 0x06000B4D RID: 2893
		[DllImport("gpg")]
		internal static extern void QuestManager_FetchList(HandleRef self, Types.DataSource data_source, int fetch_flags, QuestManager.FetchListCallback callback, IntPtr callback_arg);

		// Token: 0x06000B4E RID: 2894
		[DllImport("gpg")]
		internal static extern void QuestManager_Accept(HandleRef self, IntPtr quest, QuestManager.AcceptCallback callback, IntPtr callback_arg);

		// Token: 0x06000B4F RID: 2895
		[DllImport("gpg")]
		internal static extern void QuestManager_ShowAllUI(HandleRef self, QuestManager.QuestUICallback callback, IntPtr callback_arg);

		// Token: 0x06000B50 RID: 2896
		[DllImport("gpg")]
		internal static extern void QuestManager_ShowUI(HandleRef self, IntPtr quest, QuestManager.QuestUICallback callback, IntPtr callback_arg);

		// Token: 0x06000B51 RID: 2897
		[DllImport("gpg")]
		internal static extern void QuestManager_ClaimMilestone(HandleRef self, IntPtr milestone, QuestManager.ClaimMilestoneCallback callback, IntPtr callback_arg);

		// Token: 0x06000B52 RID: 2898
		[DllImport("gpg")]
		internal static extern void QuestManager_Fetch(HandleRef self, Types.DataSource data_source, string quest_id, QuestManager.FetchCallback callback, IntPtr callback_arg);

		// Token: 0x06000B53 RID: 2899
		[DllImport("gpg")]
		internal static extern void QuestManager_FetchResponse_Dispose(HandleRef self);

		// Token: 0x06000B54 RID: 2900
		[DllImport("gpg")]
		internal static extern CommonErrorStatus.ResponseStatus QuestManager_FetchResponse_GetStatus(HandleRef self);

		// Token: 0x06000B55 RID: 2901
		[DllImport("gpg")]
		internal static extern IntPtr QuestManager_FetchResponse_GetData(HandleRef self);

		// Token: 0x06000B56 RID: 2902
		[DllImport("gpg")]
		internal static extern void QuestManager_FetchListResponse_Dispose(HandleRef self);

		// Token: 0x06000B57 RID: 2903
		[DllImport("gpg")]
		internal static extern CommonErrorStatus.ResponseStatus QuestManager_FetchListResponse_GetStatus(HandleRef self);

		// Token: 0x06000B58 RID: 2904
		[DllImport("gpg")]
		internal static extern UIntPtr QuestManager_FetchListResponse_GetData_Length(HandleRef self);

		// Token: 0x06000B59 RID: 2905
		[DllImport("gpg")]
		internal static extern IntPtr QuestManager_FetchListResponse_GetData_GetElement(HandleRef self, UIntPtr index);

		// Token: 0x06000B5A RID: 2906
		[DllImport("gpg")]
		internal static extern void QuestManager_AcceptResponse_Dispose(HandleRef self);

		// Token: 0x06000B5B RID: 2907
		[DllImport("gpg")]
		internal static extern CommonErrorStatus.QuestAcceptStatus QuestManager_AcceptResponse_GetStatus(HandleRef self);

		// Token: 0x06000B5C RID: 2908
		[DllImport("gpg")]
		internal static extern IntPtr QuestManager_AcceptResponse_GetAcceptedQuest(HandleRef self);

		// Token: 0x06000B5D RID: 2909
		[DllImport("gpg")]
		internal static extern void QuestManager_ClaimMilestoneResponse_Dispose(HandleRef self);

		// Token: 0x06000B5E RID: 2910
		[DllImport("gpg")]
		internal static extern CommonErrorStatus.QuestClaimMilestoneStatus QuestManager_ClaimMilestoneResponse_GetStatus(HandleRef self);

		// Token: 0x06000B5F RID: 2911
		[DllImport("gpg")]
		internal static extern IntPtr QuestManager_ClaimMilestoneResponse_GetClaimedMilestone(HandleRef self);

		// Token: 0x06000B60 RID: 2912
		[DllImport("gpg")]
		internal static extern IntPtr QuestManager_ClaimMilestoneResponse_GetQuest(HandleRef self);

		// Token: 0x06000B61 RID: 2913
		[DllImport("gpg")]
		internal static extern void QuestManager_QuestUIResponse_Dispose(HandleRef self);

		// Token: 0x06000B62 RID: 2914
		[DllImport("gpg")]
		internal static extern CommonErrorStatus.UIStatus QuestManager_QuestUIResponse_GetStatus(HandleRef self);

		// Token: 0x06000B63 RID: 2915
		[DllImport("gpg")]
		internal static extern IntPtr QuestManager_QuestUIResponse_GetAcceptedQuest(HandleRef self);

		// Token: 0x06000B64 RID: 2916
		[DllImport("gpg")]
		internal static extern IntPtr QuestManager_QuestUIResponse_GetMilestoneToClaim(HandleRef self);

		// Token: 0x02000DFD RID: 3581
		// (Invoke) Token: 0x06006DB2 RID: 28082
		internal delegate void FetchCallback(IntPtr arg0, IntPtr arg1);

		// Token: 0x02000DFE RID: 3582
		// (Invoke) Token: 0x06006DB6 RID: 28086
		internal delegate void FetchListCallback(IntPtr arg0, IntPtr arg1);

		// Token: 0x02000DFF RID: 3583
		// (Invoke) Token: 0x06006DBA RID: 28090
		internal delegate void AcceptCallback(IntPtr arg0, IntPtr arg1);

		// Token: 0x02000E00 RID: 3584
		// (Invoke) Token: 0x06006DBE RID: 28094
		internal delegate void ClaimMilestoneCallback(IntPtr arg0, IntPtr arg1);

		// Token: 0x02000E01 RID: 3585
		// (Invoke) Token: 0x06006DC2 RID: 28098
		internal delegate void QuestUICallback(IntPtr arg0, IntPtr arg1);
	}
}
