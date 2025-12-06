using System;
using System.Runtime.InteropServices;
using System.Text;
using GooglePlayGames.BasicApi.Nearby;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke
{
	// Token: 0x020001B5 RID: 437
	internal class NativeConnectionRequest : BaseReferenceHolder
	{
		// Token: 0x06000E2B RID: 3627 RVA: 0x0002DE44 File Offset: 0x0002C044
		internal NativeConnectionRequest(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x06000E2C RID: 3628 RVA: 0x0002DE50 File Offset: 0x0002C050
		internal string RemoteEndpointId()
		{
			return PInvokeUtilities.OutParamsToString((StringBuilder out_arg, UIntPtr out_size) => NearbyConnectionTypes.ConnectionRequest_GetRemoteEndpointId(base.SelfPtr(), out_arg, out_size));
		}

		// Token: 0x06000E2D RID: 3629 RVA: 0x0002DE64 File Offset: 0x0002C064
		internal string RemoteDeviceId()
		{
			return PInvokeUtilities.OutParamsToString((StringBuilder out_arg, UIntPtr out_size) => NearbyConnectionTypes.ConnectionRequest_GetRemoteDeviceId(base.SelfPtr(), out_arg, out_size));
		}

		// Token: 0x06000E2E RID: 3630 RVA: 0x0002DE78 File Offset: 0x0002C078
		internal string RemoteEndpointName()
		{
			return PInvokeUtilities.OutParamsToString((StringBuilder out_arg, UIntPtr out_size) => NearbyConnectionTypes.ConnectionRequest_GetRemoteEndpointName(base.SelfPtr(), out_arg, out_size));
		}

		// Token: 0x06000E2F RID: 3631 RVA: 0x0002DE8C File Offset: 0x0002C08C
		internal byte[] Payload()
		{
			return PInvokeUtilities.OutParamsToArray<byte>((byte[] out_arg, UIntPtr out_size) => NearbyConnectionTypes.ConnectionRequest_GetPayload(base.SelfPtr(), out_arg, out_size));
		}

		// Token: 0x06000E30 RID: 3632 RVA: 0x0002DEA0 File Offset: 0x0002C0A0
		protected override void CallDispose(HandleRef selfPointer)
		{
			NearbyConnectionTypes.ConnectionRequest_Dispose(selfPointer);
		}

		// Token: 0x06000E31 RID: 3633 RVA: 0x0002DEA8 File Offset: 0x0002C0A8
		internal ConnectionRequest AsRequest()
		{
			ConnectionRequest result = new ConnectionRequest(this.RemoteEndpointId(), this.RemoteDeviceId(), this.RemoteEndpointName(), NearbyConnectionsManager.ServiceId, this.Payload());
			return result;
		}

		// Token: 0x06000E32 RID: 3634 RVA: 0x0002DEDC File Offset: 0x0002C0DC
		internal static NativeConnectionRequest FromPointer(IntPtr pointer)
		{
			if (pointer == IntPtr.Zero)
			{
				return null;
			}
			return new NativeConnectionRequest(pointer);
		}
	}
}
