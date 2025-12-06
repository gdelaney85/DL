using System;
using System.Runtime.InteropServices;
using AOT;
using GooglePlayGames.Native.Cwrapper;
using GooglePlayGames.OurUtils;

namespace GooglePlayGames.Native.PInvoke
{
	// Token: 0x020001A3 RID: 419
	internal sealed class AndroidPlatformConfiguration : PlatformConfiguration
	{
		// Token: 0x06000D8D RID: 3469 RVA: 0x0002C6FC File Offset: 0x0002A8FC
		private AndroidPlatformConfiguration(IntPtr selfPointer) : base(selfPointer)
		{
		}

		// Token: 0x06000D8E RID: 3470 RVA: 0x0002C708 File Offset: 0x0002A908
		internal void SetActivity(IntPtr activity)
		{
			AndroidPlatformConfiguration.AndroidPlatformConfiguration_SetActivity(base.SelfPtr(), activity);
		}

		// Token: 0x06000D8F RID: 3471 RVA: 0x0002C718 File Offset: 0x0002A918
		internal void SetOptionalIntentHandlerForUI(Action<IntPtr> intentHandler)
		{
			Misc.CheckNotNull<Action<IntPtr>>(intentHandler);
			AndroidPlatformConfiguration.AndroidPlatformConfiguration_SetOptionalIntentHandlerForUI(base.SelfPtr(), new AndroidPlatformConfiguration.IntentHandler(AndroidPlatformConfiguration.InternalIntentHandler), Callbacks.ToIntPtr(intentHandler));
		}

		// Token: 0x06000D90 RID: 3472 RVA: 0x0002C74C File Offset: 0x0002A94C
		protected override void CallDispose(HandleRef selfPointer)
		{
			AndroidPlatformConfiguration.AndroidPlatformConfiguration_Dispose(selfPointer);
		}

		// Token: 0x06000D91 RID: 3473 RVA: 0x0002C754 File Offset: 0x0002A954
		[MonoPInvokeCallback(typeof(AndroidPlatformConfiguration.IntentHandlerInternal))]
		private static void InternalIntentHandler(IntPtr intent, IntPtr userData)
		{
			Callbacks.PerformInternalCallback("AndroidPlatformConfiguration#InternalIntentHandler", Callbacks.Type.Permanent, intent, userData);
		}

		// Token: 0x06000D92 RID: 3474 RVA: 0x0002C764 File Offset: 0x0002A964
		internal static AndroidPlatformConfiguration Create()
		{
			return new AndroidPlatformConfiguration(AndroidPlatformConfiguration.AndroidPlatformConfiguration_Construct());
		}

		// Token: 0x02000E19 RID: 3609
		// (Invoke) Token: 0x06006E22 RID: 28194
		private delegate void IntentHandlerInternal(IntPtr intent, IntPtr userData);
	}
}
