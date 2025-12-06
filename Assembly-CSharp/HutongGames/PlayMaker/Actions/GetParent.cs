using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000703 RID: 1795
	[Tooltip("Gets the Parent of a Game Object.")]
	[ActionCategory(ActionCategory.GameObject)]
	public class GetParent : FsmStateAction
	{
		// Token: 0x060037D2 RID: 14290 RVA: 0x000F0E60 File Offset: 0x000EF060
		public override void Reset()
		{
			this.gameObject = null;
			this.storeResult = null;
		}

		// Token: 0x060037D3 RID: 14291 RVA: 0x000F0E70 File Offset: 0x000EF070
		public override void OnEnter()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget != null)
			{
				this.storeResult.Value = ((!(ownerDefaultTarget.transform.parent == null)) ? ownerDefaultTarget.transform.parent.gameObject : null);
			}
			else
			{
				this.storeResult.Value = null;
			}
			base.Finish();
		}

		// Token: 0x0400291C RID: 10524
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x0400291D RID: 10525
		[UIHint(UIHint.Variable)]
		public FsmGameObject storeResult;
	}
}
