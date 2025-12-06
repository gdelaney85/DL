using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000608 RID: 1544
	[Tooltip("Sets the layer's current weight")]
	[ActionCategory(ActionCategory.Animator)]
	public class SetAnimatorLayerWeight : FsmStateAction
	{
		// Token: 0x060033E0 RID: 13280 RVA: 0x000E3258 File Offset: 0x000E1458
		public override void Reset()
		{
			this.gameObject = null;
			this.layerIndex = null;
			this.layerWeight = null;
			this.everyFrame = false;
		}

		// Token: 0x060033E1 RID: 13281 RVA: 0x000E3278 File Offset: 0x000E1478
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
			this.DoLayerWeight();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060033E2 RID: 13282 RVA: 0x000E32E8 File Offset: 0x000E14E8
		public override void OnUpdate()
		{
			this.DoLayerWeight();
		}

		// Token: 0x060033E3 RID: 13283 RVA: 0x000E32F0 File Offset: 0x000E14F0
		private void DoLayerWeight()
		{
			if (this._animator == null)
			{
				return;
			}
			this._animator.SetLayerWeight(this.layerIndex.Value, this.layerWeight.Value);
		}

		// Token: 0x040024DC RID: 9436
		[RequiredField]
		[CheckForComponent(typeof(Animator))]
		[Tooltip("The Target. An Animator component is required")]
		public FsmOwnerDefault gameObject;

		// Token: 0x040024DD RID: 9437
		[Tooltip("The layer's index")]
		[RequiredField]
		public FsmInt layerIndex;

		// Token: 0x040024DE RID: 9438
		[RequiredField]
		[Tooltip("Sets the layer's current weight")]
		public FsmFloat layerWeight;

		// Token: 0x040024DF RID: 9439
		[Tooltip("Repeat every frame. Useful for changing over time.")]
		public bool everyFrame;

		// Token: 0x040024E0 RID: 9440
		private Animator _animator;
	}
}
