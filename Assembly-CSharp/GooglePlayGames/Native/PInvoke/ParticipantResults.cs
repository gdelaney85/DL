using System;
using System.Runtime.InteropServices;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke
{
	// Token: 0x020001CD RID: 461
	internal class ParticipantResults : BaseReferenceHolder
	{
		// Token: 0x06000F29 RID: 3881 RVA: 0x0002FBC4 File Offset: 0x0002DDC4
		internal ParticipantResults(IntPtr selfPointer) : base(selfPointer)
		{
		}

		// Token: 0x06000F2A RID: 3882 RVA: 0x0002FBD0 File Offset: 0x0002DDD0
		internal bool HasResultsForParticipant(string participantId)
		{
			return ParticipantResults.ParticipantResults_HasResultsForParticipant(base.SelfPtr(), participantId);
		}

		// Token: 0x06000F2B RID: 3883 RVA: 0x0002FBE0 File Offset: 0x0002DDE0
		internal uint PlacingForParticipant(string participantId)
		{
			return ParticipantResults.ParticipantResults_PlaceForParticipant(base.SelfPtr(), participantId);
		}

		// Token: 0x06000F2C RID: 3884 RVA: 0x0002FBF0 File Offset: 0x0002DDF0
		internal Types.MatchResult ResultsForParticipant(string participantId)
		{
			return ParticipantResults.ParticipantResults_MatchResultForParticipant(base.SelfPtr(), participantId);
		}

		// Token: 0x06000F2D RID: 3885 RVA: 0x0002FC00 File Offset: 0x0002DE00
		internal ParticipantResults WithResult(string participantId, uint placing, Types.MatchResult result)
		{
			return new ParticipantResults(ParticipantResults.ParticipantResults_WithResult(base.SelfPtr(), participantId, placing, result));
		}

		// Token: 0x06000F2E RID: 3886 RVA: 0x0002FC18 File Offset: 0x0002DE18
		protected override void CallDispose(HandleRef selfPointer)
		{
			ParticipantResults.ParticipantResults_Dispose(selfPointer);
		}
	}
}
