using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200075A RID: 1882
	[Tooltip("Check if this machine has a public IP address.")]
	[ActionCategory(ActionCategory.Network)]
	public class NetworkHavePublicIpAddress : FsmStateAction
	{
		// Token: 0x0600393C RID: 14652 RVA: 0x000F58E4 File Offset: 0x000F3AE4
		public override void Reset()
		{
			this.havePublicIpAddress = null;
			this.publicIpAddressFoundEvent = null;
			this.publicIpAddressNotFoundEvent = null;
		}

		// Token: 0x0600393D RID: 14653 RVA: 0x000F58FC File Offset: 0x000F3AFC
		public override void OnEnter()
		{
			bool flag = Network.HavePublicAddress();
			this.havePublicIpAddress.Value = flag;
			if (flag && this.publicIpAddressFoundEvent != null)
			{
				base.Fsm.Event(this.publicIpAddressFoundEvent);
			}
			else if (!flag && this.publicIpAddressNotFoundEvent != null)
			{
				base.Fsm.Event(this.publicIpAddressNotFoundEvent);
			}
			base.Finish();
		}

		// Token: 0x04002AAD RID: 10925
		[UIHint(UIHint.Variable)]
		[Tooltip("True if this machine has a public IP address")]
		public FsmBool havePublicIpAddress;

		// Token: 0x04002AAE RID: 10926
		[Tooltip("Event to send if this machine has a public IP address")]
		public FsmEvent publicIpAddressFoundEvent;

		// Token: 0x04002AAF RID: 10927
		[Tooltip("Event to send if this machine has no public IP address")]
		public FsmEvent publicIpAddressNotFoundEvent;
	}
}
