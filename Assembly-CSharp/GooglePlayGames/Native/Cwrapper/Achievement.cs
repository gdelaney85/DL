using System;
using System.Runtime.InteropServices;
using System.Text;

namespace GooglePlayGames.Native.Cwrapper
{
	// Token: 0x02000131 RID: 305
	internal static class Achievement
	{
		// Token: 0x06000A6D RID: 2669
		[DllImport("gpg")]
		internal static extern uint Achievement_TotalSteps(HandleRef self);

		// Token: 0x06000A6E RID: 2670
		[DllImport("gpg")]
		internal static extern UIntPtr Achievement_Description(HandleRef self, StringBuilder out_arg, UIntPtr out_size);

		// Token: 0x06000A6F RID: 2671
		[DllImport("gpg")]
		internal static extern void Achievement_Dispose(HandleRef self);

		// Token: 0x06000A70 RID: 2672
		[DllImport("gpg")]
		internal static extern UIntPtr Achievement_UnlockedIconUrl(HandleRef self, StringBuilder out_arg, UIntPtr out_size);

		// Token: 0x06000A71 RID: 2673
		[DllImport("gpg")]
		internal static extern ulong Achievement_LastModifiedTime(HandleRef self);

		// Token: 0x06000A72 RID: 2674
		[DllImport("gpg")]
		internal static extern UIntPtr Achievement_RevealedIconUrl(HandleRef self, StringBuilder out_arg, UIntPtr out_size);

		// Token: 0x06000A73 RID: 2675
		[DllImport("gpg")]
		internal static extern uint Achievement_CurrentSteps(HandleRef self);

		// Token: 0x06000A74 RID: 2676
		[DllImport("gpg")]
		internal static extern Types.AchievementState Achievement_State(HandleRef self);

		// Token: 0x06000A75 RID: 2677
		[DllImport("gpg")]
		[return: MarshalAs(UnmanagedType.I1)]
		internal static extern bool Achievement_Valid(HandleRef self);

		// Token: 0x06000A76 RID: 2678
		[DllImport("gpg")]
		internal static extern ulong Achievement_LastModified(HandleRef self);

		// Token: 0x06000A77 RID: 2679
		[DllImport("gpg")]
		internal static extern ulong Achievement_XP(HandleRef self);

		// Token: 0x06000A78 RID: 2680
		[DllImport("gpg")]
		internal static extern Types.AchievementType Achievement_Type(HandleRef self);

		// Token: 0x06000A79 RID: 2681
		[DllImport("gpg")]
		internal static extern UIntPtr Achievement_Id(HandleRef self, StringBuilder out_arg, UIntPtr out_size);

		// Token: 0x06000A7A RID: 2682
		[DllImport("gpg")]
		internal static extern UIntPtr Achievement_Name(HandleRef self, StringBuilder out_arg, UIntPtr out_size);
	}
}
