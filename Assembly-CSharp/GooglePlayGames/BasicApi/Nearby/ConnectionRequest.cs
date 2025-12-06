using System;
using GooglePlayGames.OurUtils;

namespace GooglePlayGames.BasicApi.Nearby
{
	// Token: 0x020000EF RID: 239
	public struct ConnectionRequest
	{
		// Token: 0x0600085C RID: 2140 RVA: 0x00022D84 File Offset: 0x00020F84
		public ConnectionRequest(string remoteEndpointId, string remoteDeviceId, string remoteEndpointName, string serviceId, byte[] payload)
		{
			Logger.d("Constructing ConnectionRequest");
			this.mRemoteEndpoint = new EndpointDetails(remoteEndpointId, remoteDeviceId, remoteEndpointName, serviceId);
			this.mPayload = Misc.CheckNotNull<byte[]>(payload);
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x0600085D RID: 2141 RVA: 0x00022DB0 File Offset: 0x00020FB0
		public EndpointDetails RemoteEndpoint
		{
			get
			{
				return this.mRemoteEndpoint;
			}
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x0600085E RID: 2142 RVA: 0x00022DB8 File Offset: 0x00020FB8
		public byte[] Payload
		{
			get
			{
				return this.mPayload;
			}
		}

		// Token: 0x04000716 RID: 1814
		private readonly EndpointDetails mRemoteEndpoint;

		// Token: 0x04000717 RID: 1815
		private readonly byte[] mPayload;
	}
}
