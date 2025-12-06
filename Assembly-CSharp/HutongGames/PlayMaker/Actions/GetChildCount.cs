using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006D3 RID: 1747
	[ActionCategory(ActionCategory.GameObject)]
	[Tooltip("Gets the number of children that a GameObject has.")]
	public class GetChildCount : FsmStateAction
	{
		// Token: 0x060036FE RID: 14078 RVA: 0x000EE510 File Offset: 0x000EC710
		public override void Reset()
		{
			this.gameObject = null;
			this.storeResult = null;
		}

		// Token: 0x060036FF RID: 14079 RVA: 0x000EE520 File Offset: 0x000EC720
		public override void OnEnter()
		{
			this.DoGetChildCount();
			base.Finish();
		}

		// Token: 0x06003700 RID: 14080 RVA: 0x000EE530 File Offset: 0x000EC730
		private void DoGetChildCount()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			this.storeResult.Value = ownerDefaultTarget.transform.childCount;
		}

		// Token: 0x04002821 RID: 10273
		[Tooltip("The GameObject to test.")]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002822 RID: 10274
		[UIHint(UIHint.Variable)]
		[Tooltip("Store the number of children in an int variable.")]
		[RequiredField]
		public FsmInt storeResult;
	}
}
