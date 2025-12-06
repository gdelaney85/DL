using System;
using System.Runtime.InteropServices;
using System.Text;

namespace GooglePlayGames.Native.Cwrapper
{
	// Token: 0x02000154 RID: 340
	internal static class QuestMilestone
	{
		// Token: 0x06000B65 RID: 2917
		[DllImport("gpg")]
		internal static extern UIntPtr QuestMilestone_EventId(HandleRef self, StringBuilder out_arg, UIntPtr out_size);

		// Token: 0x06000B66 RID: 2918
		[DllImport("gpg")]
		internal static extern ulong QuestMilestone_CurrentCount(HandleRef self);

		// Token: 0x06000B67 RID: 2919
		[DllImport("gpg")]
		internal static extern IntPtr QuestMilestone_Copy(HandleRef self);

		// Token: 0x06000B68 RID: 2920
		[DllImport("gpg")]
		internal static extern void QuestMilestone_Dispose(HandleRef self);

		// Token: 0x06000B69 RID: 2921
		[DllImport("gpg")]
		internal static extern ulong QuestMilestone_TargetCount(HandleRef self);

		// Token: 0x06000B6A RID: 2922
		[DllImport("gpg")]
		internal static extern UIntPtr QuestMilestone_QuestId(HandleRef self, StringBuilder out_arg, UIntPtr out_size);

		// Token: 0x06000B6B RID: 2923
		[DllImport("gpg")]
		internal static extern UIntPtr QuestMilestone_CompletionRewardData(HandleRef self, [In] [Out] byte[] out_arg, UIntPtr out_size);

		// Token: 0x06000B6C RID: 2924
		[DllImport("gpg")]
		internal static extern Types.QuestMilestoneState QuestMilestone_State(HandleRef self);

		// Token: 0x06000B6D RID: 2925
		[DllImport("gpg")]
		[return: MarshalAs(UnmanagedType.I1)]
		internal static extern bool QuestMilestone_Valid(HandleRef self);

		// Token: 0x06000B6E RID: 2926
		[DllImport("gpg")]
		internal static extern UIntPtr QuestMilestone_Id(HandleRef self, StringBuilder out_arg, UIntPtr out_size);
	}
}
