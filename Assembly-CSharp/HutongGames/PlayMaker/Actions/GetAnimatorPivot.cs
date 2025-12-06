using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020005F8 RID: 1528
	[ActionCategory(ActionCategory.Animator)]
	[Tooltip("Returns the pivot weight and/or position. The pivot is the most stable point between the avatar's left and right foot.\n For a weight value of 0, the left foot is the most stable point For a value of 1, the right foot is the most stable point")]
	public class GetAnimatorPivot : FsmStateActionAnimatorBase
	{
		// Token: 0x06003392 RID: 13202 RVA: 0x000E2088 File Offset: 0x000E0288
		public override void Reset()
		{
			base.Reset();
			this.gameObject = null;
			this.pivotWeight = null;
			this.pivotPosition = null;
		}

		// Token: 0x06003393 RID: 13203 RVA: 0x000E20A8 File Offset: 0x000E02A8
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
			this.DoCheckPivot();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003394 RID: 13204 RVA: 0x000E2118 File Offset: 0x000E0318
		public override void OnActionUpdate()
		{
			this.DoCheckPivot();
		}

		// Token: 0x06003395 RID: 13205 RVA: 0x000E2120 File Offset: 0x000E0320
		private void DoCheckPivot()
		{
			if (this._animator == null)
			{
				return;
			}
			if (!this.pivotWeight.IsNone)
			{
				this.pivotWeight.Value = this._animator.pivotWeight;
			}
			if (!this.pivotPosition.IsNone)
			{
				this.pivotPosition.Value = this._animator.pivotPosition;
			}
		}

		// Token: 0x0400248F RID: 9359
		[RequiredField]
		[Tooltip("The target. An Animator component is required")]
		[CheckForComponent(typeof(Animator))]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002490 RID: 9360
		[ActionSection("Results")]
		[UIHint(UIHint.Variable)]
		[Tooltip("The pivot is the most stable point between the avatar's left and right foot.\n For a value of 0, the left foot is the most stable point For a value of 1, the right foot is the most stable point")]
		public FsmFloat pivotWeight;

		// Token: 0x04002491 RID: 9361
		[Tooltip("The pivot is the most stable point between the avatar's left and right foot.\n For a value of 0, the left foot is the most stable point For a value of 1, the right foot is the most stable point")]
		[UIHint(UIHint.Variable)]
		public FsmVector3 pivotPosition;

		// Token: 0x04002492 RID: 9362
		private Animator _animator;
	}
}
