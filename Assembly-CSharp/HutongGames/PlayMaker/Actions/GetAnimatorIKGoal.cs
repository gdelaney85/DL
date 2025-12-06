using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020005EC RID: 1516
	[ActionCategory(ActionCategory.Animator)]
	[Tooltip("Gets the position, rotation and weights of an IK goal. A GameObject can be set to use for the position and rotation")]
	public class GetAnimatorIKGoal : FsmStateActionAnimatorBase
	{
		// Token: 0x0600335B RID: 13147 RVA: 0x000E12B4 File Offset: 0x000DF4B4
		public override void Reset()
		{
			base.Reset();
			this.gameObject = null;
			this.iKGoal = null;
			this.goal = null;
			this.position = null;
			this.rotation = null;
			this.positionWeight = null;
			this.rotationWeight = null;
		}

		// Token: 0x0600335C RID: 13148 RVA: 0x000E12F0 File Offset: 0x000DF4F0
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
			GameObject value = this.goal.Value;
			if (value != null)
			{
				this._transform = value.transform;
			}
			this.DoGetIKGoal();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600335D RID: 13149 RVA: 0x000E1384 File Offset: 0x000DF584
		public override void OnActionUpdate()
		{
			this.DoGetIKGoal();
		}

		// Token: 0x0600335E RID: 13150 RVA: 0x000E138C File Offset: 0x000DF58C
		private void DoGetIKGoal()
		{
			if (this._animator == null)
			{
				return;
			}
			this._iKGoal = (AvatarIKGoal)this.iKGoal.Value;
			if (this._transform != null)
			{
				this._transform.position = this._animator.GetIKPosition(this._iKGoal);
				this._transform.rotation = this._animator.GetIKRotation(this._iKGoal);
			}
			if (!this.position.IsNone)
			{
				this.position.Value = this._animator.GetIKPosition(this._iKGoal);
			}
			if (!this.rotation.IsNone)
			{
				this.rotation.Value = this._animator.GetIKRotation(this._iKGoal);
			}
			if (!this.positionWeight.IsNone)
			{
				this.positionWeight.Value = this._animator.GetIKPositionWeight(this._iKGoal);
			}
			if (!this.rotationWeight.IsNone)
			{
				this.rotationWeight.Value = this._animator.GetIKRotationWeight(this._iKGoal);
			}
		}

		// Token: 0x04002449 RID: 9289
		[CheckForComponent(typeof(Animator))]
		[RequiredField]
		[Tooltip("The target. An Animator component is required")]
		public FsmOwnerDefault gameObject;

		// Token: 0x0400244A RID: 9290
		[ObjectType(typeof(AvatarIKGoal))]
		[Tooltip("The IK goal")]
		public FsmEnum iKGoal;

		// Token: 0x0400244B RID: 9291
		[Tooltip("The gameObject to apply ik goal position and rotation to")]
		[UIHint(UIHint.Variable)]
		[ActionSection("Results")]
		public FsmGameObject goal;

		// Token: 0x0400244C RID: 9292
		[UIHint(UIHint.Variable)]
		[Tooltip("Gets The position of the ik goal. If Goal GameObject define, position is used as an offset from Goal")]
		public FsmVector3 position;

		// Token: 0x0400244D RID: 9293
		[Tooltip("Gets The rotation of the ik goal.If Goal GameObject define, rotation is used as an offset from Goal")]
		[UIHint(UIHint.Variable)]
		public FsmQuaternion rotation;

		// Token: 0x0400244E RID: 9294
		[UIHint(UIHint.Variable)]
		[Tooltip("Gets The translative weight of an IK goal (0 = at the original animation before IK, 1 = at the goal)")]
		public FsmFloat positionWeight;

		// Token: 0x0400244F RID: 9295
		[Tooltip("Gets the rotational weight of an IK goal (0 = rotation before IK, 1 = rotation at the IK goal)")]
		[UIHint(UIHint.Variable)]
		public FsmFloat rotationWeight;

		// Token: 0x04002450 RID: 9296
		private Animator _animator;

		// Token: 0x04002451 RID: 9297
		private Transform _transform;

		// Token: 0x04002452 RID: 9298
		private AvatarIKGoal _iKGoal;
	}
}
