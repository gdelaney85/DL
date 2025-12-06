using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper
{
	// Token: 0x02000142 RID: 322
	internal static class InternalHooks
	{
		// Token: 0x06000AB8 RID: 2744
		[DllImport("gpg")]
		internal static extern void InternalHooks_ConfigureForUnityPlugin(HandleRef builder);

		// Token: 0x06000AB9 RID: 2745
		[DllImport("gpg")]
		internal static extern IntPtr InternalHooks_GetApiClient(HandleRef services);
	}
}
