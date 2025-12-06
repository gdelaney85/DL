using System;

namespace GooglePlayGames.BasicApi.Multiplayer
{
	// Token: 0x020000E2 RID: 226
	public interface ITurnBasedMultiplayerClient
	{
		// Token: 0x06000814 RID: 2068
		void CreateQuickMatch(uint minOpponents, uint maxOpponents, uint variant, Action<bool, TurnBasedMatch> callback);

		// Token: 0x06000815 RID: 2069
		void CreateQuickMatch(uint minOpponents, uint maxOpponents, uint variant, ulong exclusiveBitmask, Action<bool, TurnBasedMatch> callback);

		// Token: 0x06000816 RID: 2070
		void CreateWithInvitationScreen(uint minOpponents, uint maxOpponents, uint variant, Action<bool, TurnBasedMatch> callback);

		// Token: 0x06000817 RID: 2071
		void CreateWithInvitationScreen(uint minOpponents, uint maxOpponents, uint variant, Action<UIStatus, TurnBasedMatch> callback);

		// Token: 0x06000818 RID: 2072
		void GetAllInvitations(Action<Invitation[]> callback);

		// Token: 0x06000819 RID: 2073
		void GetAllMatches(Action<TurnBasedMatch[]> callback);

		// Token: 0x0600081A RID: 2074
		void AcceptFromInbox(Action<bool, TurnBasedMatch> callback);

		// Token: 0x0600081B RID: 2075
		void AcceptInvitation(string invitationId, Action<bool, TurnBasedMatch> callback);

		// Token: 0x0600081C RID: 2076
		void RegisterMatchDelegate(MatchDelegate del);

		// Token: 0x0600081D RID: 2077
		void TakeTurn(TurnBasedMatch match, byte[] data, string pendingParticipantId, Action<bool> callback);

		// Token: 0x0600081E RID: 2078
		int GetMaxMatchDataSize();

		// Token: 0x0600081F RID: 2079
		void Finish(TurnBasedMatch match, byte[] data, MatchOutcome outcome, Action<bool> callback);

		// Token: 0x06000820 RID: 2080
		void AcknowledgeFinished(TurnBasedMatch match, Action<bool> callback);

		// Token: 0x06000821 RID: 2081
		void Leave(TurnBasedMatch match, Action<bool> callback);

		// Token: 0x06000822 RID: 2082
		void LeaveDuringTurn(TurnBasedMatch match, string pendingParticipantId, Action<bool> callback);

		// Token: 0x06000823 RID: 2083
		void Cancel(TurnBasedMatch match, Action<bool> callback);

		// Token: 0x06000824 RID: 2084
		void Rematch(TurnBasedMatch match, Action<bool, TurnBasedMatch> callback);

		// Token: 0x06000825 RID: 2085
		void DeclineInvitation(string invitationId);
	}
}
