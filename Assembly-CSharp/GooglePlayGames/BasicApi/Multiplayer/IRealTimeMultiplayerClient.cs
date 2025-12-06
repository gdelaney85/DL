using System;
using System.Collections.Generic;

namespace GooglePlayGames.BasicApi.Multiplayer
{
	// Token: 0x020000E1 RID: 225
	public interface IRealTimeMultiplayerClient
	{
		// Token: 0x06000802 RID: 2050
		void CreateQuickGame(uint minOpponents, uint maxOpponents, uint variant, RealTimeMultiplayerListener listener);

		// Token: 0x06000803 RID: 2051
		void CreateQuickGame(uint minOpponents, uint maxOpponents, uint variant, ulong exclusiveBitMask, RealTimeMultiplayerListener listener);

		// Token: 0x06000804 RID: 2052
		void CreateWithInvitationScreen(uint minOpponents, uint maxOppponents, uint variant, RealTimeMultiplayerListener listener);

		// Token: 0x06000805 RID: 2053
		void ShowWaitingRoomUI();

		// Token: 0x06000806 RID: 2054
		void GetAllInvitations(Action<Invitation[]> callback);

		// Token: 0x06000807 RID: 2055
		void AcceptFromInbox(RealTimeMultiplayerListener listener);

		// Token: 0x06000808 RID: 2056
		void AcceptInvitation(string invitationId, RealTimeMultiplayerListener listener);

		// Token: 0x06000809 RID: 2057
		void SendMessageToAll(bool reliable, byte[] data);

		// Token: 0x0600080A RID: 2058
		void SendMessageToAll(bool reliable, byte[] data, int offset, int length);

		// Token: 0x0600080B RID: 2059
		void SendMessage(bool reliable, string participantId, byte[] data);

		// Token: 0x0600080C RID: 2060
		void SendMessage(bool reliable, string participantId, byte[] data, int offset, int length);

		// Token: 0x0600080D RID: 2061
		List<Participant> GetConnectedParticipants();

		// Token: 0x0600080E RID: 2062
		Participant GetSelf();

		// Token: 0x0600080F RID: 2063
		Participant GetParticipant(string participantId);

		// Token: 0x06000810 RID: 2064
		Invitation GetInvitation();

		// Token: 0x06000811 RID: 2065
		void LeaveRoom();

		// Token: 0x06000812 RID: 2066
		bool IsRoomConnected();

		// Token: 0x06000813 RID: 2067
		void DeclineInvitation(string invitationId);
	}
}
