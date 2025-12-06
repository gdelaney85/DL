using System;
using System.Runtime.InteropServices;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke
{
	// Token: 0x020001E1 RID: 481
	internal class RealtimeRoomConfig : BaseReferenceHolder
	{
		// Token: 0x06000FC1 RID: 4033 RVA: 0x00030ED8 File Offset: 0x0002F0D8
		internal RealtimeRoomConfig(IntPtr selfPointer) : base(selfPointer)
		{
		}

		// Token: 0x06000FC2 RID: 4034 RVA: 0x00030EE4 File Offset: 0x0002F0E4
		protected override void CallDispose(HandleRef selfPointer)
		{
			RealTimeRoomConfig.RealTimeRoomConfig_Dispose(selfPointer);
		}

		// Token: 0x06000FC3 RID: 4035 RVA: 0x00030EEC File Offset: 0x0002F0EC
		internal static RealtimeRoomConfig FromPointer(IntPtr selfPointer)
		{
			if (selfPointer.Equals(IntPtr.Zero))
			{
				return null;
			}
			return new RealtimeRoomConfig(selfPointer);
		}
	}
}
