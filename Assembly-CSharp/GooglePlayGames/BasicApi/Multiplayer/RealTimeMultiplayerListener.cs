using System;

namespace GooglePlayGames.BasicApi.Multiplayer
{
	// Token: 0x020000EA RID: 234
	public interface RealTimeMultiplayerListener
	{
		// Token: 0x06000840 RID: 2112
		void OnRoomSetupProgress(float percent);

		// Token: 0x06000841 RID: 2113
		void OnRoomConnected(bool success);

		// Token: 0x06000842 RID: 2114
		void OnLeftRoom();

		// Token: 0x06000843 RID: 2115
		void OnParticipantLeft(Participant participant);

		// Token: 0x06000844 RID: 2116
		void OnPeersConnected(string[] participantIds);

		// Token: 0x06000845 RID: 2117
		void OnPeersDisconnected(string[] participantIds);

		// Token: 0x06000846 RID: 2118
		void OnRealTimeMessageReceived(bool isReliable, string senderId, byte[] data);
	}
}
