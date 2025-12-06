using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using GooglePlayGames.BasicApi.Multiplayer;
using GooglePlayGames.Native.Cwrapper;
using GooglePlayGames.OurUtils;

namespace GooglePlayGames.Native.PInvoke
{
	// Token: 0x020001C9 RID: 457
	internal class NativeTurnBasedMatch : BaseReferenceHolder
	{
		// Token: 0x06000EE4 RID: 3812 RVA: 0x0002F0AC File Offset: 0x0002D2AC
		internal NativeTurnBasedMatch(IntPtr selfPointer) : base(selfPointer)
		{
		}

		// Token: 0x06000EE5 RID: 3813 RVA: 0x0002F0B8 File Offset: 0x0002D2B8
		internal uint AvailableAutomatchSlots()
		{
			return GooglePlayGames.Native.Cwrapper.TurnBasedMatch.TurnBasedMatch_AutomatchingSlotsAvailable(base.SelfPtr());
		}

		// Token: 0x06000EE6 RID: 3814 RVA: 0x0002F0C8 File Offset: 0x0002D2C8
		internal ulong CreationTime()
		{
			return GooglePlayGames.Native.Cwrapper.TurnBasedMatch.TurnBasedMatch_CreationTime(base.SelfPtr());
		}

		// Token: 0x06000EE7 RID: 3815 RVA: 0x0002F0D8 File Offset: 0x0002D2D8
		internal IEnumerable<MultiplayerParticipant> Participants()
		{
			return PInvokeUtilities.ToEnumerable<MultiplayerParticipant>(GooglePlayGames.Native.Cwrapper.TurnBasedMatch.TurnBasedMatch_Participants_Length(base.SelfPtr()), (UIntPtr index) => new MultiplayerParticipant(GooglePlayGames.Native.Cwrapper.TurnBasedMatch.TurnBasedMatch_Participants_GetElement(base.SelfPtr(), index)));
		}

		// Token: 0x06000EE8 RID: 3816 RVA: 0x0002F0F8 File Offset: 0x0002D2F8
		internal uint Version()
		{
			return GooglePlayGames.Native.Cwrapper.TurnBasedMatch.TurnBasedMatch_Version(base.SelfPtr());
		}

		// Token: 0x06000EE9 RID: 3817 RVA: 0x0002F108 File Offset: 0x0002D308
		internal uint Variant()
		{
			return GooglePlayGames.Native.Cwrapper.TurnBasedMatch.TurnBasedMatch_Variant(base.SelfPtr());
		}

		// Token: 0x06000EEA RID: 3818 RVA: 0x0002F118 File Offset: 0x0002D318
		internal ParticipantResults Results()
		{
			return new ParticipantResults(GooglePlayGames.Native.Cwrapper.TurnBasedMatch.TurnBasedMatch_ParticipantResults(base.SelfPtr()));
		}

		// Token: 0x06000EEB RID: 3819 RVA: 0x0002F12C File Offset: 0x0002D32C
		internal MultiplayerParticipant ParticipantWithId(string participantId)
		{
			foreach (MultiplayerParticipant multiplayerParticipant in this.Participants())
			{
				if (multiplayerParticipant.Id().Equals(participantId))
				{
					return multiplayerParticipant;
				}
				multiplayerParticipant.Dispose();
			}
			return null;
		}

		// Token: 0x06000EEC RID: 3820 RVA: 0x0002F1AC File Offset: 0x0002D3AC
		internal MultiplayerParticipant PendingParticipant()
		{
			MultiplayerParticipant multiplayerParticipant = new MultiplayerParticipant(GooglePlayGames.Native.Cwrapper.TurnBasedMatch.TurnBasedMatch_PendingParticipant(base.SelfPtr()));
			if (!multiplayerParticipant.Valid())
			{
				multiplayerParticipant.Dispose();
				return null;
			}
			return multiplayerParticipant;
		}

		// Token: 0x06000EED RID: 3821 RVA: 0x0002F1E0 File Offset: 0x0002D3E0
		internal Types.MatchStatus MatchStatus()
		{
			return GooglePlayGames.Native.Cwrapper.TurnBasedMatch.TurnBasedMatch_Status(base.SelfPtr());
		}

		// Token: 0x06000EEE RID: 3822 RVA: 0x0002F1F0 File Offset: 0x0002D3F0
		internal string Description()
		{
			return PInvokeUtilities.OutParamsToString((StringBuilder out_string, UIntPtr size) => GooglePlayGames.Native.Cwrapper.TurnBasedMatch.TurnBasedMatch_Description(base.SelfPtr(), out_string, size));
		}

		// Token: 0x06000EEF RID: 3823 RVA: 0x0002F204 File Offset: 0x0002D404
		internal bool HasRematchId()
		{
			string text = this.RematchId();
			return string.IsNullOrEmpty(text) || !text.Equals("(null)");
		}

		// Token: 0x06000EF0 RID: 3824 RVA: 0x0002F234 File Offset: 0x0002D434
		internal string RematchId()
		{
			return PInvokeUtilities.OutParamsToString((StringBuilder out_string, UIntPtr size) => GooglePlayGames.Native.Cwrapper.TurnBasedMatch.TurnBasedMatch_RematchId(base.SelfPtr(), out_string, size));
		}

		// Token: 0x06000EF1 RID: 3825 RVA: 0x0002F248 File Offset: 0x0002D448
		internal byte[] Data()
		{
			if (!GooglePlayGames.Native.Cwrapper.TurnBasedMatch.TurnBasedMatch_HasData(base.SelfPtr()))
			{
				Logger.d("Match has no data.");
				return null;
			}
			return PInvokeUtilities.OutParamsToArray<byte>((byte[] bytes, UIntPtr size) => GooglePlayGames.Native.Cwrapper.TurnBasedMatch.TurnBasedMatch_Data(base.SelfPtr(), bytes, size));
		}

		// Token: 0x06000EF2 RID: 3826 RVA: 0x0002F284 File Offset: 0x0002D484
		internal string Id()
		{
			return PInvokeUtilities.OutParamsToString((StringBuilder out_string, UIntPtr size) => GooglePlayGames.Native.Cwrapper.TurnBasedMatch.TurnBasedMatch_Id(base.SelfPtr(), out_string, size));
		}

		// Token: 0x06000EF3 RID: 3827 RVA: 0x0002F298 File Offset: 0x0002D498
		protected override void CallDispose(HandleRef selfPointer)
		{
			GooglePlayGames.Native.Cwrapper.TurnBasedMatch.TurnBasedMatch_Dispose(selfPointer);
		}

		// Token: 0x06000EF4 RID: 3828 RVA: 0x0002F2A0 File Offset: 0x0002D4A0
		internal GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch AsTurnBasedMatch(string selfPlayerId)
		{
			List<Participant> list = new List<Participant>();
			string selfParticipantId = null;
			string pendingParticipantId = null;
			using (MultiplayerParticipant multiplayerParticipant = this.PendingParticipant())
			{
				if (multiplayerParticipant != null)
				{
					pendingParticipantId = multiplayerParticipant.Id();
				}
			}
			foreach (MultiplayerParticipant multiplayerParticipant2 in this.Participants())
			{
				using (multiplayerParticipant2)
				{
					using (NativePlayer nativePlayer = multiplayerParticipant2.Player())
					{
						if (nativePlayer != null && nativePlayer.Id().Equals(selfPlayerId))
						{
							selfParticipantId = multiplayerParticipant2.Id();
						}
					}
					list.Add(multiplayerParticipant2.AsParticipant());
				}
			}
			bool canRematch = this.MatchStatus() == Types.MatchStatus.COMPLETED && !this.HasRematchId();
			return new GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch(this.Id(), this.Data(), canRematch, selfParticipantId, list, this.AvailableAutomatchSlots(), pendingParticipantId, NativeTurnBasedMatch.ToTurnStatus(this.MatchStatus()), NativeTurnBasedMatch.ToMatchStatus(pendingParticipantId, this.MatchStatus()), this.Variant(), this.Version());
		}

		// Token: 0x06000EF5 RID: 3829 RVA: 0x0002F438 File Offset: 0x0002D638
		private static GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch.MatchTurnStatus ToTurnStatus(Types.MatchStatus status)
		{
			switch (status)
			{
			case Types.MatchStatus.INVITED:
				return GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch.MatchTurnStatus.Invited;
			case Types.MatchStatus.THEIR_TURN:
				return GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch.MatchTurnStatus.TheirTurn;
			case Types.MatchStatus.MY_TURN:
				return GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch.MatchTurnStatus.MyTurn;
			case Types.MatchStatus.PENDING_COMPLETION:
				return GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch.MatchTurnStatus.Complete;
			case Types.MatchStatus.COMPLETED:
				return GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch.MatchTurnStatus.Complete;
			case Types.MatchStatus.CANCELED:
				return GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch.MatchTurnStatus.Complete;
			case Types.MatchStatus.EXPIRED:
				return GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch.MatchTurnStatus.Complete;
			default:
				return GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch.MatchTurnStatus.Unknown;
			}
		}

		// Token: 0x06000EF6 RID: 3830 RVA: 0x0002F480 File Offset: 0x0002D680
		private static GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch.MatchStatus ToMatchStatus(string pendingParticipantId, Types.MatchStatus status)
		{
			switch (status)
			{
			case Types.MatchStatus.INVITED:
				return GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch.MatchStatus.Active;
			case Types.MatchStatus.THEIR_TURN:
				return (pendingParticipantId != null) ? GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch.MatchStatus.Active : GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch.MatchStatus.AutoMatching;
			case Types.MatchStatus.MY_TURN:
				return GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch.MatchStatus.Active;
			case Types.MatchStatus.PENDING_COMPLETION:
				return GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch.MatchStatus.Complete;
			case Types.MatchStatus.COMPLETED:
				return GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch.MatchStatus.Complete;
			case Types.MatchStatus.CANCELED:
				return GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch.MatchStatus.Cancelled;
			case Types.MatchStatus.EXPIRED:
				return GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch.MatchStatus.Expired;
			default:
				return GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch.MatchStatus.Unknown;
			}
		}

		// Token: 0x06000EF7 RID: 3831 RVA: 0x0002F4D4 File Offset: 0x0002D6D4
		internal static NativeTurnBasedMatch FromPointer(IntPtr selfPointer)
		{
			if (PInvokeUtilities.IsNull(selfPointer))
			{
				return null;
			}
			return new NativeTurnBasedMatch(selfPointer);
		}
	}
}
