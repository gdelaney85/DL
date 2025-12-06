using System;
using System.Runtime.InteropServices;
using System.Text;

namespace GooglePlayGames.Native.Cwrapper
{
	// Token: 0x0200016D RID: 365
	internal static class TurnBasedMatch
	{
		// Token: 0x06000BFE RID: 3070
		[DllImport("gpg")]
		internal static extern uint TurnBasedMatch_AutomatchingSlotsAvailable(HandleRef self);

		// Token: 0x06000BFF RID: 3071
		[DllImport("gpg")]
		internal static extern ulong TurnBasedMatch_CreationTime(HandleRef self);

		// Token: 0x06000C00 RID: 3072
		[DllImport("gpg")]
		internal static extern UIntPtr TurnBasedMatch_Participants_Length(HandleRef self);

		// Token: 0x06000C01 RID: 3073
		[DllImport("gpg")]
		internal static extern IntPtr TurnBasedMatch_Participants_GetElement(HandleRef self, UIntPtr index);

		// Token: 0x06000C02 RID: 3074
		[DllImport("gpg")]
		internal static extern uint TurnBasedMatch_Version(HandleRef self);

		// Token: 0x06000C03 RID: 3075
		[DllImport("gpg")]
		internal static extern IntPtr TurnBasedMatch_ParticipantResults(HandleRef self);

		// Token: 0x06000C04 RID: 3076
		[DllImport("gpg")]
		internal static extern Types.MatchStatus TurnBasedMatch_Status(HandleRef self);

		// Token: 0x06000C05 RID: 3077
		[DllImport("gpg")]
		internal static extern UIntPtr TurnBasedMatch_Description(HandleRef self, StringBuilder out_arg, UIntPtr out_size);

		// Token: 0x06000C06 RID: 3078
		[DllImport("gpg")]
		internal static extern IntPtr TurnBasedMatch_PendingParticipant(HandleRef self);

		// Token: 0x06000C07 RID: 3079
		[DllImport("gpg")]
		internal static extern uint TurnBasedMatch_Variant(HandleRef self);

		// Token: 0x06000C08 RID: 3080
		[DllImport("gpg")]
		[return: MarshalAs(UnmanagedType.I1)]
		internal static extern bool TurnBasedMatch_HasPreviousMatchData(HandleRef self);

		// Token: 0x06000C09 RID: 3081
		[DllImport("gpg")]
		internal static extern UIntPtr TurnBasedMatch_Data(HandleRef self, [In] [Out] byte[] out_arg, UIntPtr out_size);

		// Token: 0x06000C0A RID: 3082
		[DllImport("gpg")]
		internal static extern IntPtr TurnBasedMatch_LastUpdatingParticipant(HandleRef self);

		// Token: 0x06000C0B RID: 3083
		[DllImport("gpg")]
		[return: MarshalAs(UnmanagedType.I1)]
		internal static extern bool TurnBasedMatch_HasData(HandleRef self);

		// Token: 0x06000C0C RID: 3084
		[DllImport("gpg")]
		internal static extern IntPtr TurnBasedMatch_SuggestedNextParticipant(HandleRef self);

		// Token: 0x06000C0D RID: 3085
		[DllImport("gpg")]
		internal static extern UIntPtr TurnBasedMatch_PreviousMatchData(HandleRef self, [In] [Out] byte[] out_arg, UIntPtr out_size);

		// Token: 0x06000C0E RID: 3086
		[DllImport("gpg")]
		internal static extern ulong TurnBasedMatch_LastUpdateTime(HandleRef self);

		// Token: 0x06000C0F RID: 3087
		[DllImport("gpg")]
		internal static extern UIntPtr TurnBasedMatch_RematchId(HandleRef self, StringBuilder out_arg, UIntPtr out_size);

		// Token: 0x06000C10 RID: 3088
		[DllImport("gpg")]
		internal static extern uint TurnBasedMatch_Number(HandleRef self);

		// Token: 0x06000C11 RID: 3089
		[DllImport("gpg")]
		[return: MarshalAs(UnmanagedType.I1)]
		internal static extern bool TurnBasedMatch_HasRematchId(HandleRef self);

		// Token: 0x06000C12 RID: 3090
		[DllImport("gpg")]
		[return: MarshalAs(UnmanagedType.I1)]
		internal static extern bool TurnBasedMatch_Valid(HandleRef self);

		// Token: 0x06000C13 RID: 3091
		[DllImport("gpg")]
		internal static extern IntPtr TurnBasedMatch_CreatingParticipant(HandleRef self);

		// Token: 0x06000C14 RID: 3092
		[DllImport("gpg")]
		internal static extern UIntPtr TurnBasedMatch_Id(HandleRef self, StringBuilder out_arg, UIntPtr out_size);

		// Token: 0x06000C15 RID: 3093
		[DllImport("gpg")]
		internal static extern void TurnBasedMatch_Dispose(HandleRef self);
	}
}
