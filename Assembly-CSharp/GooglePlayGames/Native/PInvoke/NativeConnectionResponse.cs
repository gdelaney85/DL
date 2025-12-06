using System;
using System.Runtime.InteropServices;
using System.Text;
using GooglePlayGames.BasicApi.Nearby;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke
{
	// Token: 0x020001B6 RID: 438
	internal class NativeConnectionResponse : BaseReferenceHolder
	{
		// Token: 0x06000E37 RID: 3639 RVA: 0x0002DF38 File Offset: 0x0002C138
		internal NativeConnectionResponse(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x06000E38 RID: 3640 RVA: 0x0002DF44 File Offset: 0x0002C144
		internal string RemoteEndpointId()
		{
			return PInvokeUtilities.OutParamsToString((StringBuilder out_arg, UIntPtr out_size) => NearbyConnectionTypes.ConnectionResponse_GetRemoteEndpointId(base.SelfPtr(), out_arg, out_size));
		}

		// Token: 0x06000E39 RID: 3641 RVA: 0x0002DF58 File Offset: 0x0002C158
		internal NearbyConnectionTypes.ConnectionResponse_ResponseCode ResponseCode()
		{
			return NearbyConnectionTypes.ConnectionResponse_GetStatus(base.SelfPtr());
		}

		// Token: 0x06000E3A RID: 3642 RVA: 0x0002DF68 File Offset: 0x0002C168
		internal byte[] Payload()
		{
			return PInvokeUtilities.OutParamsToArray<byte>((byte[] out_arg, UIntPtr out_size) => NearbyConnectionTypes.ConnectionResponse_GetPayload(base.SelfPtr(), out_arg, out_size));
		}

		// Token: 0x06000E3B RID: 3643 RVA: 0x0002DF7C File Offset: 0x0002C17C
		protected override void CallDispose(HandleRef selfPointer)
		{
			NearbyConnectionTypes.ConnectionResponse_Dispose(selfPointer);
		}

		// Token: 0x06000E3C RID: 3644 RVA: 0x0002DF84 File Offset: 0x0002C184
		internal ConnectionResponse AsResponse(long localClientId)
		{
			NearbyConnectionTypes.ConnectionResponse_ResponseCode connectionResponse_ResponseCode = this.ResponseCode();
			switch (connectionResponse_ResponseCode + 4)
			{
			case (NearbyConnectionTypes.ConnectionResponse_ResponseCode)0:
				return ConnectionResponse.EndpointNotConnected(localClientId, this.RemoteEndpointId());
			case NearbyConnectionTypes.ConnectionResponse_ResponseCode.ACCEPTED:
				return ConnectionResponse.AlreadyConnected(localClientId, this.RemoteEndpointId());
			case NearbyConnectionTypes.ConnectionResponse_ResponseCode.REJECTED:
				return ConnectionResponse.NetworkNotConnected(localClientId, this.RemoteEndpointId());
			case (NearbyConnectionTypes.ConnectionResponse_ResponseCode)3:
				return ConnectionResponse.InternalError(localClientId, this.RemoteEndpointId());
			case (NearbyConnectionTypes.ConnectionResponse_ResponseCode)5:
				return ConnectionResponse.Accepted(localClientId, this.RemoteEndpointId(), this.Payload());
			case (NearbyConnectionTypes.ConnectionResponse_ResponseCode)6:
				return ConnectionResponse.Rejected(localClientId, this.RemoteEndpointId());
			}
			throw new InvalidOperationException("Found connection response of unknown type: " + this.ResponseCode());
		}

		// Token: 0x06000E3D RID: 3645 RVA: 0x0002E030 File Offset: 0x0002C230
		internal static NativeConnectionResponse FromPointer(IntPtr pointer)
		{
			if (pointer == IntPtr.Zero)
			{
				return null;
			}
			return new NativeConnectionResponse(pointer);
		}
	}
}
