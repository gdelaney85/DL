using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020005F4 RID: 1524
	[Tooltip("Gets the layer's current weight")]
	[ActionCategory(ActionCategory.Animator)]
	public class GetAnimatorLayerWeight : FsmStateActionAnimatorBase
	{
		// Token: 0x0600337F RID: 13183 RVA: 0x000E1B60 File Offset: 0x000DFD60
		public override void Reset()
		{
			base.Reset();
			this.gameObject = null;
			this.layerIndex = null;
			this.layerWeight = null;
		}

		// Token: 0x06003380 RID: 13184 RVA: 0x000E1B80 File Offset: 0x000DFD80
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
			this.GetLayerWeight();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003381 RID: 13185 RVA: 0x000E1BF0 File Offset: 0x000DFDF0
		public override void OnActionUpdate()
		{
			this.GetLayerWeight();
		}

		// Token: 0x06003382 RID: 13186 RVA: 0x000E1BF8 File Offset: 0x000DFDF8
		private void GetLayerWeight()
		{
			if (this._animator != null)
			{
				this.layerWeight.Value = this._animator.GetLayerWeight(this.layerIndex.Value);
			}
		}

		// Token: 0x04002475 RID: 9333
		[Tooltip("The target.")]
		[CheckForComponent(typeof(Animator))]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002476 RID: 9334
		[Tooltip("The layer's index")]
		[RequiredField]
		public FsmInt layerIndex;

		// Token: 0x04002477 RID: 9335
		[ActionSection("Results")]
		[UIHint(UIHint.Variable)]
		[Tooltip("The layer's current weight")]
		[RequiredField]
		public FsmFloat layerWeight;

		// Token: 0x04002478 RID: 9336
		private Animator _animator;
	}
}
