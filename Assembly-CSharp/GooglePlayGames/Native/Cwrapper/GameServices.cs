using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper
{
	// Token: 0x02000141 RID: 321
	internal static class GameServices
	{
		// Token: 0x06000AB3 RID: 2739
		[DllImport("gpg")]
		internal static extern void GameServices_Flush(HandleRef self, GameServices.FlushCallback callback, IntPtr callback_arg);

		// Token: 0x06000AB4 RID: 2740
		[DllImport("gpg")]
		[return: MarshalAs(UnmanagedType.I1)]
		internal static extern bool GameServices_IsAuthorized(HandleRef self);

		// Token: 0x06000AB5 RID: 2741
		[DllImport("gpg")]
		internal static extern void GameServices_Dispose(HandleRef self);

		// Token: 0x06000AB6 RID: 2742
		[DllImport("gpg")]
		internal static extern void GameServices_SignOut(HandleRef self);

		// Token: 0x06000AB7 RID: 2743
		[DllImport("gpg")]
		internal static extern void GameServices_StartAuthorizationUI(HandleRef self);

		// Token: 0x02000DEB RID: 3563
		// (Invoke) Token: 0x06006D6A RID: 28010
		internal delegate void FlushCallback(CommonErrorStatus.FlushStatus arg0, IntPtr arg1);
	}
}
