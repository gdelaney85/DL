using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper
{
	// Token: 0x02000133 RID: 307
	internal static class AndroidPlatformConfiguration
	{
		// Token: 0x06000A89 RID: 2697
		[DllImport("gpg")]
		internal static extern void AndroidPlatformConfiguration_SetOnLaunchedWithSnapshot(HandleRef self, AndroidPlatformConfiguration.OnLaunchedWithSnapshotCallback callback, IntPtr callback_arg);

		// Token: 0x06000A8A RID: 2698
		[DllImport("gpg")]
		internal static extern IntPtr AndroidPlatformConfiguration_Construct();

		// Token: 0x06000A8B RID: 2699
		[DllImport("gpg")]
		internal static extern void AndroidPlatformConfiguration_SetOptionalIntentHandlerForUI(HandleRef self, AndroidPlatformConfiguration.IntentHandler intent_handler, IntPtr intent_handler_arg);

		// Token: 0x06000A8C RID: 2700
		[DllImport("gpg")]
		internal static extern void AndroidPlatformConfiguration_Dispose(HandleRef self);

		// Token: 0x06000A8D RID: 2701
		[DllImport("gpg")]
		[return: MarshalAs(UnmanagedType.I1)]
		internal static extern bool AndroidPlatformConfiguration_Valid(HandleRef self);

		// Token: 0x06000A8E RID: 2702
		[DllImport("gpg")]
		internal static extern void AndroidPlatformConfiguration_SetActivity(HandleRef self, IntPtr android_app_activity);

		// Token: 0x06000A8F RID: 2703
		[DllImport("gpg")]
		internal static extern void AndroidPlatformConfiguration_SetOnLaunchedWithQuest(HandleRef self, AndroidPlatformConfiguration.OnLaunchedWithQuestCallback callback, IntPtr callback_arg);

		// Token: 0x02000DDE RID: 3550
		// (Invoke) Token: 0x06006D36 RID: 27958
		internal delegate void IntentHandler(IntPtr arg0, IntPtr arg1);

		// Token: 0x02000DDF RID: 3551
		// (Invoke) Token: 0x06006D3A RID: 27962
		internal delegate void OnLaunchedWithSnapshotCallback(IntPtr arg0, IntPtr arg1);

		// Token: 0x02000DE0 RID: 3552
		// (Invoke) Token: 0x06006D3E RID: 27966
		internal delegate void OnLaunchedWithQuestCallback(IntPtr arg0, IntPtr arg1);
	}
}
