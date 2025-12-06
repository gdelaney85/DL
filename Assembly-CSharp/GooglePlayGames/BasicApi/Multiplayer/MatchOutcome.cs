using System;
using System.Collections.Generic;

namespace GooglePlayGames.BasicApi.Multiplayer
{
	// Token: 0x020000E5 RID: 229
	public class MatchOutcome
	{
		// Token: 0x0600082D RID: 2093 RVA: 0x00022818 File Offset: 0x00020A18
		public void SetParticipantResult(string participantId, MatchOutcome.ParticipantResult result, uint placement)
		{
			if (!this.mParticipantIds.Contains(participantId))
			{
				this.mParticipantIds.Add(participantId);
			}
			this.mPlacements[participantId] = placement;
			this.mResults[participantId] = result;
		}

		// Token: 0x0600082E RID: 2094 RVA: 0x0002285C File Offset: 0x00020A5C
		public void SetParticipantResult(string participantId, MatchOutcome.ParticipantResult result)
		{
			this.SetParticipantResult(participantId, result, 0U);
		}

		// Token: 0x0600082F RID: 2095 RVA: 0x00022868 File Offset: 0x00020A68
		public void SetParticipantResult(string participantId, uint placement)
		{
			this.SetParticipantResult(participantId, MatchOutcome.ParticipantResult.Unset, placement);
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x06000830 RID: 2096 RVA: 0x00022874 File Offset: 0x00020A74
		public List<string> ParticipantIds
		{
			get
			{
				return this.mParticipantIds;
			}
		}

		// Token: 0x06000831 RID: 2097 RVA: 0x0002287C File Offset: 0x00020A7C
		public MatchOutcome.ParticipantResult GetResultFor(string participantId)
		{
			return (!this.mResults.ContainsKey(participantId)) ? MatchOutcome.ParticipantResult.Unset : this.mResults[participantId];
		}

		// Token: 0x06000832 RID: 2098 RVA: 0x000228A4 File Offset: 0x00020AA4
		public uint GetPlacementFor(string participantId)
		{
			return (!this.mPlacements.ContainsKey(participantId)) ? 0U : this.mPlacements[participantId];
		}

		// Token: 0x06000833 RID: 2099 RVA: 0x000228CC File Offset: 0x00020ACC
		public override string ToString()
		{
			string str = "[MatchOutcome";
			foreach (string text in this.mParticipantIds)
			{
				str += string.Format(" {0}->({1},{2})", text, this.GetResultFor(text), this.GetPlacementFor(text));
			}
			return str + "]";
		}

		// Token: 0x040006E2 RID: 1762
		public const uint PlacementUnset = 0U;

		// Token: 0x040006E3 RID: 1763
		private List<string> mParticipantIds = new List<string>();

		// Token: 0x040006E4 RID: 1764
		private Dictionary<string, uint> mPlacements = new Dictionary<string, uint>();

		// Token: 0x040006E5 RID: 1765
		private Dictionary<string, MatchOutcome.ParticipantResult> mResults = new Dictionary<string, MatchOutcome.ParticipantResult>();

		// Token: 0x020000E6 RID: 230
		public enum ParticipantResult
		{
			// Token: 0x040006E7 RID: 1767
			Unset = -1,
			// Token: 0x040006E8 RID: 1768
			None,
			// Token: 0x040006E9 RID: 1769
			Win,
			// Token: 0x040006EA RID: 1770
			Loss,
			// Token: 0x040006EB RID: 1771
			Tie
		}
	}
}
