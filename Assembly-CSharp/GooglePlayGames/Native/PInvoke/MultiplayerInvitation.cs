using System;
using System.Runtime.InteropServices;
using System.Text;
using GooglePlayGames.BasicApi.Multiplayer;
using GooglePlayGames.Native.Cwrapper;
using GooglePlayGames.OurUtils;

namespace GooglePlayGames.Native.PInvoke
{
	// Token: 0x020001B1 RID: 433
	internal class MultiplayerInvitation : BaseReferenceHolder
	{
		// Token: 0x06000DF8 RID: 3576 RVA: 0x0002D8C8 File Offset: 0x0002BAC8
		internal MultiplayerInvitation(IntPtr selfPointer) : base(selfPointer)
		{
		}

		// Token: 0x06000DF9 RID: 3577 RVA: 0x0002D8D4 File Offset: 0x0002BAD4
		internal MultiplayerParticipant Inviter()
		{
			MultiplayerParticipant multiplayerParticipant = new MultiplayerParticipant(MultiplayerInvitation.MultiplayerInvitation_InvitingParticipant(base.SelfPtr()));
			if (!multiplayerParticipant.Valid())
			{
				multiplayerParticipant.Dispose();
				return null;
			}
			return multiplayerParticipant;
		}

		// Token: 0x06000DFA RID: 3578 RVA: 0x0002D908 File Offset: 0x0002BB08
		internal uint Variant()
		{
			return MultiplayerInvitation.MultiplayerInvitation_Variant(base.SelfPtr());
		}

		// Token: 0x06000DFB RID: 3579 RVA: 0x0002D918 File Offset: 0x0002BB18
		internal Types.MultiplayerInvitationType Type()
		{
			return MultiplayerInvitation.MultiplayerInvitation_Type(base.SelfPtr());
		}

		// Token: 0x06000DFC RID: 3580 RVA: 0x0002D928 File Offset: 0x0002BB28
		internal string Id()
		{
			return PInvokeUtilities.OutParamsToString((StringBuilder out_string, UIntPtr size) => MultiplayerInvitation.MultiplayerInvitation_Id(base.SelfPtr(), out_string, size));
		}

		// Token: 0x06000DFD RID: 3581 RVA: 0x0002D93C File Offset: 0x0002BB3C
		protected override void CallDispose(HandleRef selfPointer)
		{
			MultiplayerInvitation.MultiplayerInvitation_Dispose(selfPointer);
		}

		// Token: 0x06000DFE RID: 3582 RVA: 0x0002D944 File Offset: 0x0002BB44
		internal uint AutomatchingSlots()
		{
			return MultiplayerInvitation.MultiplayerInvitation_AutomatchingSlotsAvailable(base.SelfPtr());
		}

		// Token: 0x06000DFF RID: 3583 RVA: 0x0002D954 File Offset: 0x0002BB54
		internal uint ParticipantCount()
		{
			return MultiplayerInvitation.MultiplayerInvitation_Participants_Length(base.SelfPtr()).ToUInt32();
		}

		// Token: 0x06000E00 RID: 3584 RVA: 0x0002D974 File Offset: 0x0002BB74
		private static Invitation.InvType ToInvType(Types.MultiplayerInvitationType invitationType)
		{
			if (invitationType == Types.MultiplayerInvitationType.TURN_BASED)
			{
				return Invitation.InvType.TurnBased;
			}
			if (invitationType != Types.MultiplayerInvitationType.REAL_TIME)
			{
				Logger.d("Found unknown invitation type: " + invitationType);
				return Invitation.InvType.Unknown;
			}
			return Invitation.InvType.RealTime;
		}

		// Token: 0x06000E01 RID: 3585 RVA: 0x0002D9B0 File Offset: 0x0002BBB0
		internal Invitation AsInvitation()
		{
			Invitation.InvType invType = MultiplayerInvitation.ToInvType(this.Type());
			string invId = this.Id();
			int variant = (int)this.Variant();
			Participant inviter;
			using (MultiplayerParticipant multiplayerParticipant = this.Inviter())
			{
				inviter = ((multiplayerParticipant != null) ? multiplayerParticipant.AsParticipant() : null);
			}
			return new Invitation(invType, invId, inviter, variant);
		}

		// Token: 0x06000E02 RID: 3586 RVA: 0x0002DA30 File Offset: 0x0002BC30
		internal static MultiplayerInvitation FromPointer(IntPtr selfPointer)
		{
			if (PInvokeUtilities.IsNull(selfPointer))
			{
				return null;
			}
			return new MultiplayerInvitation(selfPointer);
		}
	}
}
