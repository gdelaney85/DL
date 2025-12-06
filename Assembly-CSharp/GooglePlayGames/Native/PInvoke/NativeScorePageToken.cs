using System;
using System.Runtime.InteropServices;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke
{
	// Token: 0x020001C3 RID: 451
	internal class NativeScorePageToken : BaseReferenceHolder
	{
		// Token: 0x06000EC1 RID: 3777 RVA: 0x0002EDA4 File Offset: 0x0002CFA4
		internal NativeScorePageToken(IntPtr selfPtr) : base(selfPtr)
		{
		}

		// Token: 0x06000EC2 RID: 3778 RVA: 0x0002EDB0 File Offset: 0x0002CFB0
		protected override void CallDispose(HandleRef selfPointer)
		{
			ScorePage.ScorePage_ScorePageToken_Dispose(selfPointer);
		}
	}
}
