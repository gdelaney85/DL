using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper
{
	// Token: 0x0200014F RID: 335
	internal static class ParticipantResults
	{
		// Token: 0x06000B20 RID: 2848
		[DllImport("gpg")]
		internal static extern IntPtr ParticipantResults_WithResult(HandleRef self, string participant_id, uint placing, Types.MatchResult result);

		// Token: 0x06000B21 RID: 2849
		[DllImport("gpg")]
		[return: MarshalAs(UnmanagedType.I1)]
		internal static extern bool ParticipantResults_Valid(HandleRef self);

		// Token: 0x06000B22 RID: 2850
		[DllImport("gpg")]
		internal static extern Types.MatchResult ParticipantResults_MatchResultForParticipant(HandleRef self, string participant_id);

		// Token: 0x06000B23 RID: 2851
		[DllImport("gpg")]
		internal static extern uint ParticipantResults_PlaceForParticipant(HandleRef self, string participant_id);

		// Token: 0x06000B24 RID: 2852
		[DllImport("gpg")]
		[return: MarshalAs(UnmanagedType.I1)]
		internal static extern bool ParticipantResults_HasResultsForParticipant(HandleRef self, string participant_id);

		// Token: 0x06000B25 RID: 2853
		[DllImport("gpg")]
		internal static extern void ParticipantResults_Dispose(HandleRef self);
	}
}
