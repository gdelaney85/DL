using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke
{
	// Token: 0x020001D4 RID: 468
	internal class PlayerSelectUIResponse : BaseReferenceHolder, IEnumerable, IEnumerable<string>
	{
		// Token: 0x06000F4E RID: 3918 RVA: 0x0003004C File Offset: 0x0002E24C
		internal PlayerSelectUIResponse(IntPtr selfPointer) : base(selfPointer)
		{
		}

		// Token: 0x06000F4F RID: 3919 RVA: 0x00030058 File Offset: 0x0002E258
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x06000F50 RID: 3920 RVA: 0x00030060 File Offset: 0x0002E260
		internal CommonErrorStatus.UIStatus Status()
		{
			return TurnBasedMultiplayerManager.TurnBasedMultiplayerManager_PlayerSelectUIResponse_GetStatus(base.SelfPtr());
		}

		// Token: 0x06000F51 RID: 3921 RVA: 0x00030070 File Offset: 0x0002E270
		private string PlayerIdAtIndex(UIntPtr index)
		{
			return PInvokeUtilities.OutParamsToString((StringBuilder out_string, UIntPtr size) => TurnBasedMultiplayerManager.TurnBasedMultiplayerManager_PlayerSelectUIResponse_GetPlayerIds_GetElement(this.SelfPtr(), index, out_string, size));
		}

		// Token: 0x06000F52 RID: 3922 RVA: 0x000300A4 File Offset: 0x0002E2A4
		public IEnumerator<string> GetEnumerator()
		{
			return PInvokeUtilities.ToEnumerator<string>(TurnBasedMultiplayerManager.TurnBasedMultiplayerManager_PlayerSelectUIResponse_GetPlayerIds_Length(base.SelfPtr()), new Func<UIntPtr, string>(this.PlayerIdAtIndex));
		}

		// Token: 0x06000F53 RID: 3923 RVA: 0x000300C4 File Offset: 0x0002E2C4
		internal uint MinimumAutomatchingPlayers()
		{
			return TurnBasedMultiplayerManager.TurnBasedMultiplayerManager_PlayerSelectUIResponse_GetMinimumAutomatchingPlayers(base.SelfPtr());
		}

		// Token: 0x06000F54 RID: 3924 RVA: 0x000300D4 File Offset: 0x0002E2D4
		internal uint MaximumAutomatchingPlayers()
		{
			return TurnBasedMultiplayerManager.TurnBasedMultiplayerManager_PlayerSelectUIResponse_GetMaximumAutomatchingPlayers(base.SelfPtr());
		}

		// Token: 0x06000F55 RID: 3925 RVA: 0x000300E4 File Offset: 0x0002E2E4
		protected override void CallDispose(HandleRef selfPointer)
		{
			TurnBasedMultiplayerManager.TurnBasedMultiplayerManager_PlayerSelectUIResponse_Dispose(selfPointer);
		}

		// Token: 0x06000F56 RID: 3926 RVA: 0x000300EC File Offset: 0x0002E2EC
		internal static PlayerSelectUIResponse FromPointer(IntPtr pointer)
		{
			if (PInvokeUtilities.IsNull(pointer))
			{
				return null;
			}
			return new PlayerSelectUIResponse(pointer);
		}
	}
}
