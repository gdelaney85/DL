using System;
using System.Runtime.InteropServices;
using System.Text;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke
{
	// Token: 0x020001BA RID: 442
	internal class NativeLeaderboard : BaseReferenceHolder
	{
		// Token: 0x06000E5F RID: 3679 RVA: 0x0002E3A4 File Offset: 0x0002C5A4
		internal NativeLeaderboard(IntPtr selfPtr) : base(selfPtr)
		{
		}

		// Token: 0x06000E60 RID: 3680 RVA: 0x0002E3B0 File Offset: 0x0002C5B0
		protected override void CallDispose(HandleRef selfPointer)
		{
			Leaderboard.Leaderboard_Dispose(selfPointer);
		}

		// Token: 0x06000E61 RID: 3681 RVA: 0x0002E3B8 File Offset: 0x0002C5B8
		internal string Title()
		{
			return PInvokeUtilities.OutParamsToString((StringBuilder out_string, UIntPtr out_size) => Leaderboard.Leaderboard_Name(base.SelfPtr(), out_string, out_size));
		}

		// Token: 0x06000E62 RID: 3682 RVA: 0x0002E3CC File Offset: 0x0002C5CC
		internal static NativeLeaderboard FromPointer(IntPtr pointer)
		{
			if (pointer.Equals(IntPtr.Zero))
			{
				return null;
			}
			return new NativeLeaderboard(pointer);
		}
	}
}
