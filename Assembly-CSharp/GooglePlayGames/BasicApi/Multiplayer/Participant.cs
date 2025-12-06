using System;

namespace GooglePlayGames.BasicApi.Multiplayer
{
	// Token: 0x020000E7 RID: 231
	public class Participant : IComparable<Participant>
	{
		// Token: 0x06000834 RID: 2100 RVA: 0x00022968 File Offset: 0x00020B68
		internal Participant(string displayName, string participantId, Participant.ParticipantStatus status, Player player, bool connectedToRoom)
		{
			this.mDisplayName = displayName;
			this.mParticipantId = participantId;
			this.mStatus = status;
			this.mPlayer = player;
			this.mIsConnectedToRoom = connectedToRoom;
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x06000835 RID: 2101 RVA: 0x000229C0 File Offset: 0x00020BC0
		public string DisplayName
		{
			get
			{
				return this.mDisplayName;
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x06000836 RID: 2102 RVA: 0x000229C8 File Offset: 0x00020BC8
		public string ParticipantId
		{
			get
			{
				return this.mParticipantId;
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x06000837 RID: 2103 RVA: 0x000229D0 File Offset: 0x00020BD0
		public Participant.ParticipantStatus Status
		{
			get
			{
				return this.mStatus;
			}
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x06000838 RID: 2104 RVA: 0x000229D8 File Offset: 0x00020BD8
		public Player Player
		{
			get
			{
				return this.mPlayer;
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x06000839 RID: 2105 RVA: 0x000229E0 File Offset: 0x00020BE0
		public bool IsConnectedToRoom
		{
			get
			{
				return this.mIsConnectedToRoom;
			}
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x0600083A RID: 2106 RVA: 0x000229E8 File Offset: 0x00020BE8
		public bool IsAutomatch
		{
			get
			{
				return this.mPlayer == null;
			}
		}

		// Token: 0x0600083B RID: 2107 RVA: 0x000229F4 File Offset: 0x00020BF4
		public override string ToString()
		{
			return string.Format("[Participant: '{0}' (id {1}), status={2}, player={3}, connected={4}]", new object[]
			{
				this.mDisplayName,
				this.mParticipantId,
				this.mStatus.ToString(),
				(this.mPlayer != null) ? this.mPlayer.ToString() : "NULL",
				this.mIsConnectedToRoom
			});
		}

		// Token: 0x0600083C RID: 2108 RVA: 0x00022A68 File Offset: 0x00020C68
		public int CompareTo(Participant other)
		{
			return this.mParticipantId.CompareTo(other.mParticipantId);
		}

		// Token: 0x0600083D RID: 2109 RVA: 0x00022A7C File Offset: 0x00020C7C
		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			if (object.ReferenceEquals(this, obj))
			{
				return true;
			}
			if (obj.GetType() != typeof(Participant))
			{
				return false;
			}
			Participant participant = (Participant)obj;
			return this.mParticipantId.Equals(participant.mParticipantId);
		}

		// Token: 0x0600083E RID: 2110 RVA: 0x00022AD0 File Offset: 0x00020CD0
		public override int GetHashCode()
		{
			return (this.mParticipantId == null) ? 0 : this.mParticipantId.GetHashCode();
		}

		// Token: 0x040006EC RID: 1772
		private string mDisplayName = string.Empty;

		// Token: 0x040006ED RID: 1773
		private string mParticipantId = string.Empty;

		// Token: 0x040006EE RID: 1774
		private Participant.ParticipantStatus mStatus = Participant.ParticipantStatus.Unknown;

		// Token: 0x040006EF RID: 1775
		private Player mPlayer;

		// Token: 0x040006F0 RID: 1776
		private bool mIsConnectedToRoom;

		// Token: 0x020000E8 RID: 232
		public enum ParticipantStatus
		{
			// Token: 0x040006F2 RID: 1778
			NotInvitedYet,
			// Token: 0x040006F3 RID: 1779
			Invited,
			// Token: 0x040006F4 RID: 1780
			Joined,
			// Token: 0x040006F5 RID: 1781
			Declined,
			// Token: 0x040006F6 RID: 1782
			Left,
			// Token: 0x040006F7 RID: 1783
			Finished,
			// Token: 0x040006F8 RID: 1784
			Unresponsive,
			// Token: 0x040006F9 RID: 1785
			Unknown
		}
	}
}
