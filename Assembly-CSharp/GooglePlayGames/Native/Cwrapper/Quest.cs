using System;
using System.Runtime.InteropServices;
using System.Text;

namespace GooglePlayGames.Native.Cwrapper
{
	// Token: 0x02000152 RID: 338
	internal static class Quest
	{
		// Token: 0x06000B40 RID: 2880
		[DllImport("gpg")]
		internal static extern UIntPtr Quest_Description(HandleRef self, StringBuilder out_arg, UIntPtr out_size);

		// Token: 0x06000B41 RID: 2881
		[DllImport("gpg")]
		internal static extern UIntPtr Quest_BannerUrl(HandleRef self, StringBuilder out_arg, UIntPtr out_size);

		// Token: 0x06000B42 RID: 2882
		[DllImport("gpg")]
		internal static extern long Quest_ExpirationTime(HandleRef self);

		// Token: 0x06000B43 RID: 2883
		[DllImport("gpg")]
		internal static extern UIntPtr Quest_IconUrl(HandleRef self, StringBuilder out_arg, UIntPtr out_size);

		// Token: 0x06000B44 RID: 2884
		[DllImport("gpg")]
		internal static extern Types.QuestState Quest_State(HandleRef self);

		// Token: 0x06000B45 RID: 2885
		[DllImport("gpg")]
		internal static extern IntPtr Quest_Copy(HandleRef self);

		// Token: 0x06000B46 RID: 2886
		[DllImport("gpg")]
		[return: MarshalAs(UnmanagedType.I1)]
		internal static extern bool Quest_Valid(HandleRef self);

		// Token: 0x06000B47 RID: 2887
		[DllImport("gpg")]
		internal static extern long Quest_StartTime(HandleRef self);

		// Token: 0x06000B48 RID: 2888
		[DllImport("gpg")]
		internal static extern void Quest_Dispose(HandleRef self);

		// Token: 0x06000B49 RID: 2889
		[DllImport("gpg")]
		internal static extern IntPtr Quest_CurrentMilestone(HandleRef self);

		// Token: 0x06000B4A RID: 2890
		[DllImport("gpg")]
		internal static extern long Quest_AcceptedTime(HandleRef self);

		// Token: 0x06000B4B RID: 2891
		[DllImport("gpg")]
		internal static extern UIntPtr Quest_Id(HandleRef self, StringBuilder out_arg, UIntPtr out_size);

		// Token: 0x06000B4C RID: 2892
		[DllImport("gpg")]
		internal static extern UIntPtr Quest_Name(HandleRef self, StringBuilder out_arg, UIntPtr out_size);
	}
}
