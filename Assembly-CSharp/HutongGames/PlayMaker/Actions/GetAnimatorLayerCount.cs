using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020005F2 RID: 1522
	[ActionCategory(ActionCategory.Animator)]
	[Tooltip("Returns the Animator controller layer count")]
	public class GetAnimatorLayerCount : FsmStateAction
	{
		// Token: 0x06003377 RID: 13175 RVA: 0x000E19F0 File Offset: 0x000DFBF0
		public override void Reset()
		{
			this.gameObject = null;
			this.layerCount = null;
		}

		// Token: 0x06003378 RID: 13176 RVA: 0x000E1A00 File Offset: 0x000DFC00
		public override void OnEnter()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				base.Finish();
				return;
			}
			this._animator = ownerDefaultTarget.GetComponent<Animator>();
			if (this._animator == null)
			{
				base.Finish();
				return;
			}
			this.DoGetLayerCount();
			base.Finish();
		}

		// Token: 0x06003379 RID: 13177 RVA: 0x000E1A64 File Offset: 0x000DFC64
		private void DoGetLayerCount()
		{
			if (this._animator == null)
			{
				return;
			}
			this.layerCount.Value = this._animator.layerCount;
		}

		// Token: 0x0400246E RID: 9326
		[Tooltip("The Target. An Animator component is required")]
		[CheckForComponent(typeof(Animator))]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x0400246F RID: 9327
		[RequiredField]
		[Tooltip("The Animator controller layer count")]
		[UIHint(UIHint.Variable)]
		[ActionSection("Results")]
		public FsmInt layerCount;

		// Token: 0x04002470 RID: 9328
		private Animator _animator;
	}
}
