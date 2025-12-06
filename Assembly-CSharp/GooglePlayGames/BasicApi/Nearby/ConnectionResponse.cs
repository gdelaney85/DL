using System;
using GooglePlayGames.OurUtils;

namespace GooglePlayGames.BasicApi.Nearby
{
	// Token: 0x020000F0 RID: 240
	public struct ConnectionResponse
	{
		// Token: 0x0600085F RID: 2143 RVA: 0x00022DC0 File Offset: 0x00020FC0
		private ConnectionResponse(long localClientId, string remoteEndpointId, ConnectionResponse.Status code, byte[] payload)
		{
			this.mLocalClientId = localClientId;
			this.mRemoteEndpointId = Misc.CheckNotNull<string>(remoteEndpointId);
			this.mResponseStatus = code;
			this.mPayload = Misc.CheckNotNull<byte[]>(payload);
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x06000861 RID: 2145 RVA: 0x00022DFC File Offset: 0x00020FFC
		public long LocalClientId
		{
			get
			{
				return this.mLocalClientId;
			}
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x06000862 RID: 2146 RVA: 0x00022E04 File Offset: 0x00021004
		public string RemoteEndpointId
		{
			get
			{
				return this.mRemoteEndpointId;
			}
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x06000863 RID: 2147 RVA: 0x00022E0C File Offset: 0x0002100C
		public ConnectionResponse.Status ResponseStatus
		{
			get
			{
				return this.mResponseStatus;
			}
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x06000864 RID: 2148 RVA: 0x00022E14 File Offset: 0x00021014
		public byte[] Payload
		{
			get
			{
				return this.mPayload;
			}
		}

		// Token: 0x06000865 RID: 2149 RVA: 0x00022E1C File Offset: 0x0002101C
		public static ConnectionResponse Rejected(long localClientId, string remoteEndpointId)
		{
			return new ConnectionResponse(localClientId, remoteEndpointId, ConnectionResponse.Status.Rejected, ConnectionResponse.EmptyPayload);
		}

		// Token: 0x06000866 RID: 2150 RVA: 0x00022E2C File Offset: 0x0002102C
		public static ConnectionResponse NetworkNotConnected(long localClientId, string remoteEndpointId)
		{
			return new ConnectionResponse(localClientId, remoteEndpointId, ConnectionResponse.Status.ErrorNetworkNotConnected, ConnectionResponse.EmptyPayload);
		}

		// Token: 0x06000867 RID: 2151 RVA: 0x00022E3C File Offset: 0x0002103C
		public static ConnectionResponse InternalError(long localClientId, string remoteEndpointId)
		{
			return new ConnectionResponse(localClientId, remoteEndpointId, ConnectionResponse.Status.ErrorInternal, ConnectionResponse.EmptyPayload);
		}

		// Token: 0x06000868 RID: 2152 RVA: 0x00022E4C File Offset: 0x0002104C
		public static ConnectionResponse EndpointNotConnected(long localClientId, string remoteEndpointId)
		{
			return new ConnectionResponse(localClientId, remoteEndpointId, ConnectionResponse.Status.ErrorEndpointNotConnected, ConnectionResponse.EmptyPayload);
		}

		// Token: 0x06000869 RID: 2153 RVA: 0x00022E5C File Offset: 0x0002105C
		public static ConnectionResponse Accepted(long localClientId, string remoteEndpointId, byte[] payload)
		{
			return new ConnectionResponse(localClientId, remoteEndpointId, ConnectionResponse.Status.Accepted, payload);
		}

		// Token: 0x0600086A RID: 2154 RVA: 0x00022E68 File Offset: 0x00021068
		public static ConnectionResponse AlreadyConnected(long localClientId, string remoteEndpointId)
		{
			return new ConnectionResponse(localClientId, remoteEndpointId, ConnectionResponse.Status.ErrorAlreadyConnected, ConnectionResponse.EmptyPayload);
		}

		// Token: 0x04000718 RID: 1816
		private static readonly byte[] EmptyPayload = new byte[0];

		// Token: 0x04000719 RID: 1817
		private readonly long mLocalClientId;

		// Token: 0x0400071A RID: 1818
		private readonly string mRemoteEndpointId;

		// Token: 0x0400071B RID: 1819
		private readonly ConnectionResponse.Status mResponseStatus;

		// Token: 0x0400071C RID: 1820
		private readonly byte[] mPayload;

		// Token: 0x020000F1 RID: 241
		public enum Status
		{
			// Token: 0x0400071E RID: 1822
			Accepted,
			// Token: 0x0400071F RID: 1823
			Rejected,
			// Token: 0x04000720 RID: 1824
			ErrorInternal,
			// Token: 0x04000721 RID: 1825
			ErrorNetworkNotConnected,
			// Token: 0x04000722 RID: 1826
			ErrorEndpointNotConnected,
			// Token: 0x04000723 RID: 1827
			ErrorAlreadyConnected
		}
	}
}
