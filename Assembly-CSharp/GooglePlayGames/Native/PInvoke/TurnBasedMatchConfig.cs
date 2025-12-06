using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke
{
	// Token: 0x020001ED RID: 493
	internal class TurnBasedMatchConfig : BaseReferenceHolder
	{
		// Token: 0x0600102F RID: 4143 RVA: 0x00031BC4 File Offset: 0x0002FDC4
		internal TurnBasedMatchConfig(IntPtr selfPointer) : base(selfPointer)
		{
		}

		// Token: 0x06001030 RID: 4144 RVA: 0x00031BD0 File Offset: 0x0002FDD0
		private string PlayerIdAtIndex(UIntPtr index)
		{
			return PInvokeUtilities.OutParamsToString((StringBuilder out_string, UIntPtr size) => TurnBasedMatchConfig.TurnBasedMatchConfig_PlayerIdsToInvite_GetElement(this.SelfPtr(), index, out_string, size));
		}

		// Token: 0x06001031 RID: 4145 RVA: 0x00031C04 File Offset: 0x0002FE04
		internal IEnumerator<string> PlayerIdsToInvite()
		{
			return PInvokeUtilities.ToEnumerator<string>(TurnBasedMatchConfig.TurnBasedMatchConfig_PlayerIdsToInvite_Length(base.SelfPtr()), new Func<UIntPtr, string>(this.PlayerIdAtIndex));
		}

		// Token: 0x06001032 RID: 4146 RVA: 0x00031C24 File Offset: 0x0002FE24
		internal uint Variant()
		{
			return TurnBasedMatchConfig.TurnBasedMatchConfig_Variant(base.SelfPtr());
		}

		// Token: 0x06001033 RID: 4147 RVA: 0x00031C34 File Offset: 0x0002FE34
		internal long ExclusiveBitMask()
		{
			return TurnBasedMatchConfig.TurnBasedMatchConfig_ExclusiveBitMask(base.SelfPtr());
		}

		// Token: 0x06001034 RID: 4148 RVA: 0x00031C44 File Offset: 0x0002FE44
		internal uint MinimumAutomatchingPlayers()
		{
			return TurnBasedMatchConfig.TurnBasedMatchConfig_MinimumAutomatchingPlayers(base.SelfPtr());
		}

		// Token: 0x06001035 RID: 4149 RVA: 0x00031C54 File Offset: 0x0002FE54
		internal uint MaximumAutomatchingPlayers()
		{
			return TurnBasedMatchConfig.TurnBasedMatchConfig_MaximumAutomatchingPlayers(base.SelfPtr());
		}

		// Token: 0x06001036 RID: 4150 RVA: 0x00031C64 File Offset: 0x0002FE64
		protected override void CallDispose(HandleRef selfPointer)
		{
			TurnBasedMatchConfig.TurnBasedMatchConfig_Dispose(selfPointer);
		}
	}
}
