using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020005F7 RID: 1527
	[Tooltip("Gets the next State information on a specified layer")]
	[ActionCategory(ActionCategory.Animator)]
	public class GetAnimatorNextStateInfo : FsmStateActionAnimatorBase
	{
		// Token: 0x0600338D RID: 13197 RVA: 0x000E1DF4 File Offset: 0x000DFFF4
		public override void Reset()
		{
			base.Reset();
			this.gameObject = null;
			this.layerIndex = null;
			this.name = null;
			this.nameHash = null;
			this.fullPathHash = null;
			this.shortPathHash = null;
			this.tagHash = null;
			this.length = null;
			this.normalizedTime = null;
			this.isStateLooping = null;
			this.loopCount = null;
			this.currentLoopProgress = null;
		}

		// Token: 0x0600338E RID: 13198 RVA: 0x000E1E5C File Offset: 0x000E005C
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
			this.GetLayerInfo();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600338F RID: 13199 RVA: 0x000E1ECC File Offset: 0x000E00CC
		public override void OnActionUpdate()
		{
			this.GetLayerInfo();
		}

		// Token: 0x06003390 RID: 13200 RVA: 0x000E1ED4 File Offset: 0x000E00D4
		private void GetLayerInfo()
		{
			if (this._animator != null)
			{
				AnimatorStateInfo nextAnimatorStateInfo = this._animator.GetNextAnimatorStateInfo(this.layerIndex.Value);
				if (!this.fullPathHash.IsNone)
				{
					this.fullPathHash.Value = nextAnimatorStateInfo.fullPathHash;
				}
				if (!this.shortPathHash.IsNone)
				{
					this.shortPathHash.Value = nextAnimatorStateInfo.shortNameHash;
				}
				if (!this.nameHash.IsNone)
				{
					this.nameHash.Value = nextAnimatorStateInfo.shortNameHash;
				}
				if (!this.name.IsNone)
				{
					this.name.Value = this._animator.GetLayerName(this.layerIndex.Value);
				}
				if (!this.tagHash.IsNone)
				{
					this.tagHash.Value = nextAnimatorStateInfo.tagHash;
				}
				if (!this.length.IsNone)
				{
					this.length.Value = nextAnimatorStateInfo.length;
				}
				if (!this.isStateLooping.IsNone)
				{
					this.isStateLooping.Value = nextAnimatorStateInfo.loop;
				}
				if (!this.normalizedTime.IsNone)
				{
					this.normalizedTime.Value = nextAnimatorStateInfo.normalizedTime;
				}
				if (!this.loopCount.IsNone || !this.currentLoopProgress.IsNone)
				{
					this.loopCount.Value = (int)Math.Truncate((double)nextAnimatorStateInfo.normalizedTime);
					this.currentLoopProgress.Value = nextAnimatorStateInfo.normalizedTime - (float)this.loopCount.Value;
				}
			}
		}

		// Token: 0x04002482 RID: 9346
		[CheckForComponent(typeof(Animator))]
		[RequiredField]
		[Tooltip("The target. An Animator component is required")]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002483 RID: 9347
		[RequiredField]
		[Tooltip("The layer's index")]
		public FsmInt layerIndex;

		// Token: 0x04002484 RID: 9348
		[Tooltip("The layer's name.")]
		[ActionSection("Results")]
		[UIHint(UIHint.Variable)]
		public FsmString name;

		// Token: 0x04002485 RID: 9349
		[UIHint(UIHint.Variable)]
		[Tooltip("The layer's name Hash. Obsolete in Unity 5, use fullPathHash or shortPathHash instead, nameHash will be the same as shortNameHash for legacy")]
		public FsmInt nameHash;

		// Token: 0x04002486 RID: 9350
		[UIHint(UIHint.Variable)]
		[Tooltip("The full path hash for this state.")]
		public FsmInt fullPathHash;

		// Token: 0x04002487 RID: 9351
		[Tooltip("The name Hash. Doest not include the parent layer's name")]
		[UIHint(UIHint.Variable)]
		public FsmInt shortPathHash;

		// Token: 0x04002488 RID: 9352
		[Tooltip("The layer's tag hash")]
		[UIHint(UIHint.Variable)]
		public FsmInt tagHash;

		// Token: 0x04002489 RID: 9353
		[UIHint(UIHint.Variable)]
		[Tooltip("Is the state looping. All animations in the state must be looping")]
		public FsmBool isStateLooping;

		// Token: 0x0400248A RID: 9354
		[Tooltip("The Current duration of the state. In seconds, can vary when the State contains a Blend Tree ")]
		[UIHint(UIHint.Variable)]
		public FsmFloat length;

		// Token: 0x0400248B RID: 9355
		[Tooltip("The integer part is the number of time a state has been looped. The fractional part is the % (0-1) of progress in the current loop")]
		[UIHint(UIHint.Variable)]
		public FsmFloat normalizedTime;

		// Token: 0x0400248C RID: 9356
		[UIHint(UIHint.Variable)]
		[Tooltip("The integer part is the number of time a state has been looped. This is extracted from the normalizedTime")]
		public FsmInt loopCount;

		// Token: 0x0400248D RID: 9357
		[Tooltip("The progress in the current loop. This is extracted from the normalizedTime")]
		[UIHint(UIHint.Variable)]
		public FsmFloat currentLoopProgress;

		// Token: 0x0400248E RID: 9358
		private Animator _animator;
	}
}
