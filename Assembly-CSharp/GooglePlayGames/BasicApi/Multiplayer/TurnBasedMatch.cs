using System;
using System.Collections.Generic;
using System.Linq;
using GooglePlayGames.OurUtils;

namespace GooglePlayGames.BasicApi.Multiplayer
{
	// Token: 0x020000EB RID: 235
	public class TurnBasedMatch
	{
		// Token: 0x06000847 RID: 2119 RVA: 0x00022AFC File Offset: 0x00020CFC
		internal TurnBasedMatch(string matchId, byte[] data, bool canRematch, string selfParticipantId, List<Participant> participants, uint availableAutomatchSlots, string pendingParticipantId, TurnBasedMatch.MatchTurnStatus turnStatus, TurnBasedMatch.MatchStatus matchStatus, uint variant, uint version)
		{
			this.mMatchId = matchId;
			this.mData = data;
			this.mCanRematch = canRematch;
			this.mSelfParticipantId = selfParticipantId;
			this.mParticipants = participants;
			this.mParticipants.Sort();
			this.mAvailableAutomatchSlots = availableAutomatchSlots;
			this.mPendingParticipantId = pendingParticipantId;
			this.mTurnStatus = turnStatus;
			this.mMatchStatus = matchStatus;
			this.mVariant = variant;
			this.mVersion = version;
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x06000848 RID: 2120 RVA: 0x00022B70 File Offset: 0x00020D70
		public string MatchId
		{
			get
			{
				return this.mMatchId;
			}
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x06000849 RID: 2121 RVA: 0x00022B78 File Offset: 0x00020D78
		public byte[] Data
		{
			get
			{
				return this.mData;
			}
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x0600084A RID: 2122 RVA: 0x00022B80 File Offset: 0x00020D80
		public bool CanRematch
		{
			get
			{
				return this.mCanRematch;
			}
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x0600084B RID: 2123 RVA: 0x00022B88 File Offset: 0x00020D88
		public string SelfParticipantId
		{
			get
			{
				return this.mSelfParticipantId;
			}
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x0600084C RID: 2124 RVA: 0x00022B90 File Offset: 0x00020D90
		public Participant Self
		{
			get
			{
				return this.GetParticipant(this.mSelfParticipantId);
			}
		}

		// Token: 0x0600084D RID: 2125 RVA: 0x00022BA0 File Offset: 0x00020DA0
		public Participant GetParticipant(string participantId)
		{
			foreach (Participant participant in this.mParticipants)
			{
				if (participant.ParticipantId.Equals(participantId))
				{
					return participant;
				}
			}
			Logger.w("Participant not found in turn-based match: " + participantId);
			return null;
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x0600084E RID: 2126 RVA: 0x00022C2C File Offset: 0x00020E2C
		public List<Participant> Participants
		{
			get
			{
				return this.mParticipants;
			}
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x0600084F RID: 2127 RVA: 0x00022C34 File Offset: 0x00020E34
		public string PendingParticipantId
		{
			get
			{
				return this.mPendingParticipantId;
			}
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x06000850 RID: 2128 RVA: 0x00022C3C File Offset: 0x00020E3C
		public Participant PendingParticipant
		{
			get
			{
				return (this.mPendingParticipantId != null) ? this.GetParticipant(this.mPendingParticipantId) : null;
			}
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x06000851 RID: 2129 RVA: 0x00022C5C File Offset: 0x00020E5C
		public TurnBasedMatch.MatchTurnStatus TurnStatus
		{
			get
			{
				return this.mTurnStatus;
			}
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x06000852 RID: 2130 RVA: 0x00022C64 File Offset: 0x00020E64
		public TurnBasedMatch.MatchStatus Status
		{
			get
			{
				return this.mMatchStatus;
			}
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x06000853 RID: 2131 RVA: 0x00022C6C File Offset: 0x00020E6C
		public uint Variant
		{
			get
			{
				return this.mVariant;
			}
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x06000854 RID: 2132 RVA: 0x00022C74 File Offset: 0x00020E74
		public uint Version
		{
			get
			{
				return this.mVersion;
			}
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x06000855 RID: 2133 RVA: 0x00022C7C File Offset: 0x00020E7C
		public uint AvailableAutomatchSlots
		{
			get
			{
				return this.mAvailableAutomatchSlots;
			}
		}

		// Token: 0x06000856 RID: 2134 RVA: 0x00022C84 File Offset: 0x00020E84
		public override string ToString()
		{
			string format = "[TurnBasedMatch: mMatchId={0}, mData={1}, mCanRematch={2}, mSelfParticipantId={3}, mParticipants={4}, mPendingParticipantId={5}, mTurnStatus={6}, mMatchStatus={7}, mVariant={8}, mVersion={9}]";
			object[] array = new object[10];
			array[0] = this.mMatchId;
			array[1] = this.mData;
			array[2] = this.mCanRematch;
			array[3] = this.mSelfParticipantId;
			array[4] = string.Join(",", (from p in this.mParticipants
			select p.ToString()).ToArray<string>());
			array[5] = this.mPendingParticipantId;
			array[6] = this.mTurnStatus;
			array[7] = this.mMatchStatus;
			array[8] = this.mVariant;
			array[9] = this.mVersion;
			return string.Format(format, array);
		}

		// Token: 0x040006FA RID: 1786
		private string mMatchId;

		// Token: 0x040006FB RID: 1787
		private byte[] mData;

		// Token: 0x040006FC RID: 1788
		private bool mCanRematch;

		// Token: 0x040006FD RID: 1789
		private uint mAvailableAutomatchSlots;

		// Token: 0x040006FE RID: 1790
		private string mSelfParticipantId;

		// Token: 0x040006FF RID: 1791
		private List<Participant> mParticipants;

		// Token: 0x04000700 RID: 1792
		private string mPendingParticipantId;

		// Token: 0x04000701 RID: 1793
		private TurnBasedMatch.MatchTurnStatus mTurnStatus;

		// Token: 0x04000702 RID: 1794
		private TurnBasedMatch.MatchStatus mMatchStatus;

		// Token: 0x04000703 RID: 1795
		private uint mVariant;

		// Token: 0x04000704 RID: 1796
		private uint mVersion;

		// Token: 0x020000EC RID: 236
		public enum MatchStatus
		{
			// Token: 0x04000707 RID: 1799
			Active,
			// Token: 0x04000708 RID: 1800
			AutoMatching,
			// Token: 0x04000709 RID: 1801
			Cancelled,
			// Token: 0x0400070A RID: 1802
			Complete,
			// Token: 0x0400070B RID: 1803
			Expired,
			// Token: 0x0400070C RID: 1804
			Unknown,
			// Token: 0x0400070D RID: 1805
			Deleted
		}

		// Token: 0x020000ED RID: 237
		public enum MatchTurnStatus
		{
			// Token: 0x0400070F RID: 1807
			Complete,
			// Token: 0x04000710 RID: 1808
			Invited,
			// Token: 0x04000711 RID: 1809
			MyTurn,
			// Token: 0x04000712 RID: 1810
			TheirTurn,
			// Token: 0x04000713 RID: 1811
			Unknown
		}
	}
}
