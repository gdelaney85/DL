using System;
using System.Runtime.InteropServices;
using System.Text;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke
{
	// Token: 0x020001B4 RID: 436
	internal class NativeAppIdentifier : BaseReferenceHolder
	{
		// Token: 0x06000E25 RID: 3621 RVA: 0x0002DDFC File Offset: 0x0002BFFC
		internal NativeAppIdentifier(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x06000E26 RID: 3622
		[DllImport("gpg")]
		internal static extern IntPtr NearbyUtils_ConstructAppIdentifier(string appId);

		// Token: 0x06000E27 RID: 3623 RVA: 0x0002DE08 File Offset: 0x0002C008
		internal string Id()
		{
			return PInvokeUtilities.OutParamsToString((StringBuilder out_arg, UIntPtr out_size) => NearbyConnectionTypes.AppIdentifier_GetIdentifier(base.SelfPtr(), out_arg, out_size));
		}

		// Token: 0x06000E28 RID: 3624 RVA: 0x0002DE1C File Offset: 0x0002C01C
		protected override void CallDispose(HandleRef selfPointer)
		{
			NearbyConnectionTypes.AppIdentifier_Dispose(selfPointer);
		}

		// Token: 0x06000E29 RID: 3625 RVA: 0x0002DE24 File Offset: 0x0002C024
		internal static NativeAppIdentifier FromString(string appId)
		{
			return new NativeAppIdentifier(NativeAppIdentifier.NearbyUtils_ConstructAppIdentifier(appId));
		}
	}
}
