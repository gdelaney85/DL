using System;
using System.Runtime.InteropServices;
using System.Text;

namespace GooglePlayGames.Native.Cwrapper
{
	// Token: 0x02000157 RID: 343
	internal static class RealTimeRoom
	{
		// Token: 0x06000B90 RID: 2960
		[DllImport("gpg")]
		internal static extern Types.RealTimeRoomStatus RealTimeRoom_Status(HandleRef self);

		// Token: 0x06000B91 RID: 2961
		[DllImport("gpg")]
		internal static extern UIntPtr RealTimeRoom_Description(HandleRef self, StringBuilder out_arg, UIntPtr out_size);

		// Token: 0x06000B92 RID: 2962
		[DllImport("gpg")]
		internal static extern uint RealTimeRoom_Variant(HandleRef self);

		// Token: 0x06000B93 RID: 2963
		[DllImport("gpg")]
		internal static extern ulong RealTimeRoom_CreationTime(HandleRef self);

		// Token: 0x06000B94 RID: 2964
		[DllImport("gpg")]
		internal static extern UIntPtr RealTimeRoom_Participants_Length(HandleRef self);

		// Token: 0x06000B95 RID: 2965
		[DllImport("gpg")]
		internal static extern IntPtr RealTimeRoom_Participants_GetElement(HandleRef self, UIntPtr index);

		// Token: 0x06000B96 RID: 2966
		[DllImport("gpg")]
		[return: MarshalAs(UnmanagedType.I1)]
		internal static extern bool RealTimeRoom_Valid(HandleRef self);

		// Token: 0x06000B97 RID: 2967
		[DllImport("gpg")]
		internal static extern uint RealTimeRoom_RemainingAutomatchingSlots(HandleRef self);

		// Token: 0x06000B98 RID: 2968
		[DllImport("gpg")]
		internal static extern ulong RealTimeRoom_AutomatchWaitEstimate(HandleRef self);

		// Token: 0x06000B99 RID: 2969
		[DllImport("gpg")]
		internal static extern IntPtr RealTimeRoom_CreatingParticipant(HandleRef self);

		// Token: 0x06000B9A RID: 2970
		[DllImport("gpg")]
		internal static extern UIntPtr RealTimeRoom_Id(HandleRef self, StringBuilder out_arg, UIntPtr out_size);

		// Token: 0x06000B9B RID: 2971
		[DllImport("gpg")]
		internal static extern void RealTimeRoom_Dispose(HandleRef self);
	}
}
