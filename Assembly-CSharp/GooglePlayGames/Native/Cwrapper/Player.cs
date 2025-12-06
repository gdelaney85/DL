using System;
using System.Runtime.InteropServices;
using System.Text;

namespace GooglePlayGames.Native.Cwrapper
{
	// Token: 0x02000150 RID: 336
	internal static class Player
	{
		// Token: 0x06000B26 RID: 2854
		[DllImport("gpg")]
		internal static extern IntPtr Player_CurrentLevel(HandleRef self);

		// Token: 0x06000B27 RID: 2855
		[DllImport("gpg")]
		internal static extern UIntPtr Player_Name(HandleRef self, StringBuilder out_arg, UIntPtr out_size);

		// Token: 0x06000B28 RID: 2856
		[DllImport("gpg")]
		internal static extern void Player_Dispose(HandleRef self);

		// Token: 0x06000B29 RID: 2857
		[DllImport("gpg")]
		internal static extern UIntPtr Player_AvatarUrl(HandleRef self, Types.ImageResolution resolution, StringBuilder out_arg, UIntPtr out_size);

		// Token: 0x06000B2A RID: 2858
		[DllImport("gpg")]
		internal static extern ulong Player_LastLevelUpTime(HandleRef self);

		// Token: 0x06000B2B RID: 2859
		[DllImport("gpg")]
		internal static extern UIntPtr Player_Title(HandleRef self, StringBuilder out_arg, UIntPtr out_size);

		// Token: 0x06000B2C RID: 2860
		[DllImport("gpg")]
		internal static extern ulong Player_CurrentXP(HandleRef self);

		// Token: 0x06000B2D RID: 2861
		[DllImport("gpg")]
		[return: MarshalAs(UnmanagedType.I1)]
		internal static extern bool Player_Valid(HandleRef self);

		// Token: 0x06000B2E RID: 2862
		[DllImport("gpg")]
		[return: MarshalAs(UnmanagedType.I1)]
		internal static extern bool Player_HasLevelInfo(HandleRef self);

		// Token: 0x06000B2F RID: 2863
		[DllImport("gpg")]
		internal static extern IntPtr Player_NextLevel(HandleRef self);

		// Token: 0x06000B30 RID: 2864
		[DllImport("gpg")]
		internal static extern UIntPtr Player_Id(HandleRef self, StringBuilder out_arg, UIntPtr out_size);
	}
}
