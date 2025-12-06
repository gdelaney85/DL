using System;
using System.Runtime.InteropServices;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke
{
	// Token: 0x020001C4 RID: 452
	internal class NativeScoreSummary : BaseReferenceHolder
	{
		// Token: 0x06000EC3 RID: 3779 RVA: 0x0002EDB8 File Offset: 0x0002CFB8
		internal NativeScoreSummary(IntPtr selfPtr) : base(selfPtr)
		{
		}

		// Token: 0x06000EC4 RID: 3780 RVA: 0x0002EDC4 File Offset: 0x0002CFC4
		protected override void CallDispose(HandleRef selfPointer)
		{
			ScoreSummary.ScoreSummary_Dispose(selfPointer);
		}

		// Token: 0x06000EC5 RID: 3781 RVA: 0x0002EDCC File Offset: 0x0002CFCC
		internal ulong ApproximateResults()
		{
			return ScoreSummary.ScoreSummary_ApproximateNumberOfScores(base.SelfPtr());
		}

		// Token: 0x06000EC6 RID: 3782 RVA: 0x0002EDDC File Offset: 0x0002CFDC
		internal NativeScore LocalUserScore()
		{
			return NativeScore.FromPointer(ScoreSummary.ScoreSummary_CurrentPlayerScore(base.SelfPtr()));
		}

		// Token: 0x06000EC7 RID: 3783 RVA: 0x0002EDF0 File Offset: 0x0002CFF0
		internal static NativeScoreSummary FromPointer(IntPtr pointer)
		{
			if (pointer.Equals(IntPtr.Zero))
			{
				return null;
			}
			return new NativeScoreSummary(pointer);
		}
	}
}
