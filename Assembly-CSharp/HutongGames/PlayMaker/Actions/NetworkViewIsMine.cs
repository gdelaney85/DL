using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000766 RID: 1894
	[ActionCategory(ActionCategory.Network)]
	[Tooltip("Test if the Network View is controlled by a GameObject.")]
	public class NetworkViewIsMine : FsmStateAction
	{
		// Token: 0x06003966 RID: 14694 RVA: 0x000F5FC0 File Offset: 0x000F41C0
		private void _getNetworkView()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			this._networkView = ownerDefaultTarget.GetComponent<NetworkView>();
		}

		// Token: 0x06003967 RID: 14695 RVA: 0x000F5FF8 File Offset: 0x000F41F8
		public override void Reset()
		{
			this.gameObject = null;
			this.isMine = null;
			this.isMineEvent = null;
			this.isNotMineEvent = null;
		}

		// Token: 0x06003968 RID: 14696 RVA: 0x000F6018 File Offset: 0x000F4218
		public override void OnEnter()
		{
			this._getNetworkView();
			this.checkIsMine();
			base.Finish();
		}

		// Token: 0x06003969 RID: 14697 RVA: 0x000F602C File Offset: 0x000F422C
		private void checkIsMine()
		{
			if (this._networkView == null)
			{
				return;
			}
			bool flag = this._networkView.isMine;
			this.isMine.Value = flag;
			if (flag)
			{
				if (this.isMineEvent != null)
				{
					base.Fsm.Event(this.isMineEvent);
				}
			}
			else if (this.isNotMineEvent != null)
			{
				base.Fsm.Event(this.isNotMineEvent);
			}
		}

		// Token: 0x04002ACF RID: 10959
		[RequiredField]
		[Tooltip("The Game Object with the NetworkView attached.")]
		[CheckForComponent(typeof(NetworkView))]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002AD0 RID: 10960
		[Tooltip("True if the network view is controlled by this object.")]
		[UIHint(UIHint.Variable)]
		public FsmBool isMine;

		// Token: 0x04002AD1 RID: 10961
		[Tooltip("Send this event if the network view controlled by this object.")]
		public FsmEvent isMineEvent;

		// Token: 0x04002AD2 RID: 10962
		[Tooltip("Send this event if the network view is NOT controlled by this object.")]
		public FsmEvent isNotMineEvent;

		// Token: 0x04002AD3 RID: 10963
		private NetworkView _networkView;
	}
}
