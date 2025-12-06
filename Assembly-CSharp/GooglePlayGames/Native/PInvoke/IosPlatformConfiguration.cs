using System;
using System.Runtime.InteropServices;
using GooglePlayGames.Native.Cwrapper;
using GooglePlayGames.OurUtils;

namespace GooglePlayGames.Native.PInvoke
{
	// Token: 0x020001AC RID: 428
	internal sealed class IosPlatformConfiguration : PlatformConfiguration
	{
		// Token: 0x06000DD8 RID: 3544 RVA: 0x0002D250 File Offset: 0x0002B450
		private IosPlatformConfiguration(IntPtr selfPointer) : base(selfPointer)
		{
		}

		// Token: 0x06000DD9 RID: 3545 RVA: 0x0002D25C File Offset: 0x0002B45C
		internal void SetClientId(string clientId)
		{
			Misc.CheckNotNull<string>(clientId);
			IosPlatformConfiguration.IosPlatformConfiguration_SetClientID(base.SelfPtr(), clientId);
		}

		// Token: 0x06000DDA RID: 3546 RVA: 0x0002D274 File Offset: 0x0002B474
		protected override void CallDispose(HandleRef selfPointer)
		{
			IosPlatformConfiguration.IosPlatformConfiguration_Dispose(selfPointer);
		}

		// Token: 0x06000DDB RID: 3547 RVA: 0x0002D27C File Offset: 0x0002B47C
		internal static IosPlatformConfiguration Create()
		{
			return new IosPlatformConfiguration(IosPlatformConfiguration.IosPlatformConfiguration_Construct());
		}
	}
}
