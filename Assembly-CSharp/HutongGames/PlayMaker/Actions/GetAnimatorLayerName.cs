using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020005F3 RID: 1523
	[ActionCategory(ActionCategory.Animator)]
	[Tooltip("Returns the name of a layer from its index")]
	public class GetAnimatorLayerName : FsmStateAction
	{
		// Token: 0x0600337B RID: 13179 RVA: 0x000E1AA4 File Offset: 0x000DFCA4
		public override void Reset()
		{
			this.gameObject = null;
			this.layerIndex = null;
			this.layerName = null;
		}

		// Token: 0x0600337C RID: 13180 RVA: 0x000E1ABC File Offset: 0x000DFCBC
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
			this.DoGetLayerName();
			base.Finish();
		}

		// Token: 0x0600337D RID: 13181 RVA: 0x000E1B20 File Offset: 0x000DFD20
		private void DoGetLayerName()
		{
			if (this._animator == null)
			{
				return;
			}
			this.layerName.Value = this._animator.GetLayerName(this.layerIndex.Value);
		}

		// Token: 0x04002471 RID: 9329
		[Tooltip("The Target. An Animator component is required")]
		[RequiredField]
		[CheckForComponent(typeof(Animator))]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002472 RID: 9330
		[RequiredField]
		[Tooltip("The layer index")]
		public FsmInt layerIndex;

		// Token: 0x04002473 RID: 9331
		[RequiredField]
		[ActionSection("Results")]
		[UIHint(UIHint.Variable)]
		[Tooltip("The layer name")]
		public FsmString layerName;

		// Token: 0x04002474 RID: 9332
		private Animator _animator;
	}
}
