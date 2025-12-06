using System;
using System.Runtime.InteropServices;
using System.Text;
using GooglePlayGames.BasicApi.Multiplayer;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke
{
	// Token: 0x020001BC RID: 444
	internal class NativePlayer : BaseReferenceHolder
	{
		// Token: 0x06000E6A RID: 3690 RVA: 0x0002E514 File Offset: 0x0002C714
		internal NativePlayer(IntPtr selfPointer) : base(selfPointer)
		{
		}

		// Token: 0x06000E6B RID: 3691 RVA: 0x0002E520 File Offset: 0x0002C720
		internal string Id()
		{
			return PInvokeUtilities.OutParamsToString((StringBuilder out_string, UIntPtr out_size) => GooglePlayGames.Native.Cwrapper.Player.Player_Id(base.SelfPtr(), out_string, out_size));
		}

		// Token: 0x06000E6C RID: 3692 RVA: 0x0002E534 File Offset: 0x0002C734
		internal string Name()
		{
			return PInvokeUtilities.OutParamsToString((StringBuilder out_string, UIntPtr out_size) => GooglePlayGames.Native.Cwrapper.Player.Player_Name(base.SelfPtr(), out_string, out_size));
		}

		// Token: 0x06000E6D RID: 3693 RVA: 0x0002E548 File Offset: 0x0002C748
		internal string AvatarURL()
		{
			return PInvokeUtilities.OutParamsToString((StringBuilder out_string, UIntPtr out_size) => GooglePlayGames.Native.Cwrapper.Player.Player_AvatarUrl(base.SelfPtr(), Types.ImageResolution.ICON, out_string, out_size));
		}

		// Token: 0x06000E6E RID: 3694 RVA: 0x0002E55C File Offset: 0x0002C75C
		protected override void CallDispose(HandleRef selfPointer)
		{
			GooglePlayGames.Native.Cwrapper.Player.Player_Dispose(selfPointer);
		}

		// Token: 0x06000E6F RID: 3695 RVA: 0x0002E564 File Offset: 0x0002C764
		internal GooglePlayGames.BasicApi.Multiplayer.Player AsPlayer()
		{
			return new GooglePlayGames.BasicApi.Multiplayer.Player(this.Name(), this.Id(), this.AvatarURL());
		}
	}
}
