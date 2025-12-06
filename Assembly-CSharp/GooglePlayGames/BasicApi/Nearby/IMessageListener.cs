using System;

namespace GooglePlayGames.BasicApi.Nearby
{
	// Token: 0x020000F5 RID: 245
	public interface IMessageListener
	{
		// Token: 0x06000893 RID: 2195
		void OnMessageReceived(string remoteEndpointId, byte[] data, bool isReliableMessage);

		// Token: 0x06000894 RID: 2196
		void OnRemoteEndpointDisconnected(string remoteEndpointId);
	}
}
