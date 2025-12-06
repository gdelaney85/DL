using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using GooglePlayGames.BasicApi.Multiplayer;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke
{
	// Token: 0x020001B2 RID: 434
	internal class MultiplayerParticipant : BaseReferenceHolder
	{
		// Token: 0x06000E04 RID: 3588 RVA: 0x0002DA58 File Offset: 0x0002BC58
		internal MultiplayerParticipant(IntPtr selfPointer) : base(selfPointer)
		{
		}

		// Token: 0x06000E06 RID: 3590 RVA: 0x0002DAB8 File Offset: 0x0002BCB8
		internal Types.ParticipantStatus Status()
		{
			return MultiplayerParticipant.MultiplayerParticipant_Status(base.SelfPtr());
		}

		// Token: 0x06000E07 RID: 3591 RVA: 0x0002DAC8 File Offset: 0x0002BCC8
		internal bool IsConnectedToRoom()
		{
			return MultiplayerParticipant.MultiplayerParticipant_IsConnectedToRoom(base.SelfPtr());
		}

		// Token: 0x06000E08 RID: 3592 RVA: 0x0002DAD8 File Offset: 0x0002BCD8
		internal string DisplayName()
		{
			return PInvokeUtilities.OutParamsToString((StringBuilder out_string, UIntPtr size) => MultiplayerParticipant.MultiplayerParticipant_DisplayName(base.SelfPtr(), out_string, size));
		}

		// Token: 0x06000E09 RID: 3593 RVA: 0x0002DAEC File Offset: 0x0002BCEC
		internal NativePlayer Player()
		{
			if (!MultiplayerParticipant.MultiplayerParticipant_HasPlayer(base.SelfPtr()))
			{
				return null;
			}
			return new NativePlayer(MultiplayerParticipant.MultiplayerParticipant_Player(base.SelfPtr()));
		}

		// Token: 0x06000E0A RID: 3594 RVA: 0x0002DB1C File Offset: 0x0002BD1C
		internal string Id()
		{
			return PInvokeUtilities.OutParamsToString((StringBuilder out_string, UIntPtr size) => MultiplayerParticipant.MultiplayerParticipant_Id(base.SelfPtr(), out_string, size));
		}

		// Token: 0x06000E0B RID: 3595 RVA: 0x0002DB30 File Offset: 0x0002BD30
		internal bool Valid()
		{
			return MultiplayerParticipant.MultiplayerParticipant_Valid(base.SelfPtr());
		}

		// Token: 0x06000E0C RID: 3596 RVA: 0x0002DB40 File Offset: 0x0002BD40
		protected override void CallDispose(HandleRef selfPointer)
		{
			MultiplayerParticipant.MultiplayerParticipant_Dispose(selfPointer);
		}

		// Token: 0x06000E0D RID: 3597 RVA: 0x0002DB48 File Offset: 0x0002BD48
		internal Participant AsParticipant()
		{
			NativePlayer nativePlayer = this.Player();
			return new Participant(this.DisplayName(), this.Id(), MultiplayerParticipant.StatusConversion[this.Status()], (nativePlayer != null) ? nativePlayer.AsPlayer() : null, this.IsConnectedToRoom());
		}

		// Token: 0x06000E0E RID: 3598 RVA: 0x0002DB98 File Offset: 0x0002BD98
		internal static MultiplayerParticipant FromPointer(IntPtr pointer)
		{
			if (PInvokeUtilities.IsNull(pointer))
			{
				return null;
			}
			return new MultiplayerParticipant(pointer);
		}

		// Token: 0x06000E0F RID: 3599 RVA: 0x0002DBB0 File Offset: 0x0002BDB0
		internal static MultiplayerParticipant AutomatchingSentinel()
		{
			return new MultiplayerParticipant(Sentinels.Sentinels_AutomatchingParticipant());
		}

		// Token: 0x0400093D RID: 2365
		private static readonly Dictionary<Types.ParticipantStatus, Participant.ParticipantStatus> StatusConversion = new Dictionary<Types.ParticipantStatus, Participant.ParticipantStatus>
		{
			{
				Types.ParticipantStatus.INVITED,
				Participant.ParticipantStatus.Invited
			},
			{
				Types.ParticipantStatus.JOINED,
				Participant.ParticipantStatus.Joined
			},
			{
				Types.ParticipantStatus.DECLINED,
				Participant.ParticipantStatus.Declined
			},
			{
				Types.ParticipantStatus.LEFT,
				Participant.ParticipantStatus.Left
			},
			{
				Types.ParticipantStatus.NOT_INVITED_YET,
				Participant.ParticipantStatus.NotInvitedYet
			},
			{
				Types.ParticipantStatus.FINISHED,
				Participant.ParticipantStatus.Finished
			},
			{
				Types.ParticipantStatus.UNRESPONSIVE,
				Participant.ParticipantStatus.Unresponsive
			}
		};
	}
}
