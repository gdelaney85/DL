using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200060A RID: 1546
	[Tooltip("Sets look at position and weights. A GameObject can be set to control the look at position, or it can be manually expressed.")]
	[ActionCategory(ActionCategory.Animator)]
	public class SetAnimatorLookAt : FsmStateAction
	{
		// Token: 0x060033E9 RID: 13289 RVA: 0x000E33EC File Offset: 0x000E15EC
		public override void Reset()
		{
			this.gameObject = null;
			this.target = null;
			this.targetPosition = new FsmVector3
			{
				UseVariable = true
			};
			this.weight = 1f;
			this.bodyWeight = 0.3f;
			this.headWeight = 0.6f;
			this.eyesWeight = 1f;
			this.clampWeight = 0.5f;
			this.everyFrame = false;
		}

		// Token: 0x060033EA RID: 13290 RVA: 0x000E3474 File Offset: 0x000E1674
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
			GameObject value = this.target.Value;
			if (value != null)
			{
				this._transform = value.transform;
			}
			this.DoSetLookAt();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060033EB RID: 13291 RVA: 0x000E3508 File Offset: 0x000E1708
		public override void DoAnimatorIK(int layerIndex)
		{
			this.DoSetLookAt();
		}

		// Token: 0x060033EC RID: 13292 RVA: 0x000E3510 File Offset: 0x000E1710
		private void DoSetLookAt()
		{
			if (this._animator == null)
			{
				return;
			}
			if (this._transform != null)
			{
				if (this.targetPosition.IsNone)
				{
					this._animator.SetLookAtPosition(this._transform.position);
				}
				else
				{
					this._animator.SetLookAtPosition(this._transform.position + this.targetPosition.Value);
				}
			}
			else if (!this.targetPosition.IsNone)
			{
				this._animator.SetLookAtPosition(this.targetPosition.Value);
			}
			if (!this.clampWeight.IsNone)
			{
				this._animator.SetLookAtWeight(this.weight.Value, this.bodyWeight.Value, this.headWeight.Value, this.eyesWeight.Value, this.clampWeight.Value);
			}
			else if (!this.eyesWeight.IsNone)
			{
				this._animator.SetLookAtWeight(this.weight.Value, this.bodyWeight.Value, this.headWeight.Value, this.eyesWeight.Value);
			}
			else if (!this.headWeight.IsNone)
			{
				this._animator.SetLookAtWeight(this.weight.Value, this.bodyWeight.Value, this.headWeight.Value);
			}
			else if (!this.bodyWeight.IsNone)
			{
				this._animator.SetLookAtWeight(this.weight.Value, this.bodyWeight.Value);
			}
			else if (!this.weight.IsNone)
			{
				this._animator.SetLookAtWeight(this.weight.Value);
			}
		}

		// Token: 0x040024E4 RID: 9444
		[CheckForComponent(typeof(Animator))]
		[RequiredField]
		[Tooltip("The target. An Animator component is required.")]
		public FsmOwnerDefault gameObject;

		// Token: 0x040024E5 RID: 9445
		[Tooltip("The gameObject to look at")]
		public FsmGameObject target;

		// Token: 0x040024E6 RID: 9446
		[Tooltip("The lookat position. If Target GameObject set, targetPosition is used as an offset from Target")]
		public FsmVector3 targetPosition;

		// Token: 0x040024E7 RID: 9447
		[HasFloatSlider(0f, 1f)]
		[Tooltip("The global weight of the LookAt, multiplier for other parameters. Range from 0 to 1")]
		public FsmFloat weight;

		// Token: 0x040024E8 RID: 9448
		[Tooltip("determines how much the body is involved in the LookAt. Range from 0 to 1")]
		[HasFloatSlider(0f, 1f)]
		public FsmFloat bodyWeight;

		// Token: 0x040024E9 RID: 9449
		[Tooltip("determines how much the head is involved in the LookAt. Range from 0 to 1")]
		[HasFloatSlider(0f, 1f)]
		public FsmFloat headWeight;

		// Token: 0x040024EA RID: 9450
		[HasFloatSlider(0f, 1f)]
		[Tooltip("determines how much the eyes are involved in the LookAt. Range from 0 to 1")]
		public FsmFloat eyesWeight;

		// Token: 0x040024EB RID: 9451
		[Tooltip("0.0 means the character is completely unrestrained in motion, 1.0 means he's completely clamped (look at becomes impossible), and 0.5 means he'll be able to move on half of the possible range (180 degrees).")]
		[HasFloatSlider(0f, 1f)]
		public FsmFloat clampWeight;

		// Token: 0x040024EC RID: 9452
		[Tooltip("Repeat every frame during OnAnimatorIK(). Useful for changing over time.")]
		public bool everyFrame;

		// Token: 0x040024ED RID: 9453
		private Animator _animator;

		// Token: 0x040024EE RID: 9454
		private Transform _transform;
	}
}
