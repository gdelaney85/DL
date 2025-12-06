using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020005E1 RID: 1505
	[Tooltip("Gets the current State information on a specified layer")]
	[ActionCategory(ActionCategory.Animator)]
	public class GetAnimatorCurrentStateInfo : FsmStateActionAnimatorBase
	{
		// Token: 0x06003326 RID: 13094 RVA: 0x000E0544 File Offset: 0x000DE744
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
			this.everyFrame = false;
		}

		// Token: 0x06003327 RID: 13095 RVA: 0x000E05B4 File Offset: 0x000DE7B4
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

		// Token: 0x06003328 RID: 13096 RVA: 0x000E0624 File Offset: 0x000DE824
		public override void OnActionUpdate()
		{
			this.GetLayerInfo();
		}

		// Token: 0x06003329 RID: 13097 RVA: 0x000E062C File Offset: 0x000DE82C
		private void GetLayerInfo()
		{
			if (this._animator != null)
			{
				AnimatorStateInfo currentAnimatorStateInfo = this._animator.GetCurrentAnimatorStateInfo(this.layerIndex.Value);
				if (!this.fullPathHash.IsNone)
				{
					this.fullPathHash.Value = currentAnimatorStateInfo.fullPathHash;
				}
				if (!this.shortPathHash.IsNone)
				{
					this.shortPathHash.Value = currentAnimatorStateInfo.shortNameHash;
				}
				if (!this.nameHash.IsNone)
				{
					this.nameHash.Value = currentAnimatorStateInfo.shortNameHash;
				}
				if (!this.name.IsNone)
				{
					this.name.Value = this._animator.GetLayerName(this.layerIndex.Value);
				}
				if (!this.tagHash.IsNone)
				{
					this.tagHash.Value = currentAnimatorStateInfo.tagHash;
				}
				if (!this.length.IsNone)
				{
					this.length.Value = currentAnimatorStateInfo.length;
				}
				if (!this.isStateLooping.IsNone)
				{
					this.isStateLooping.Value = currentAnimatorStateInfo.loop;
				}
				if (!this.normalizedTime.IsNone)
				{
					this.normalizedTime.Value = currentAnimatorStateInfo.normalizedTime;
				}
				if (!this.loopCount.IsNone || !this.currentLoopProgress.IsNone)
				{
					this.loopCount.Value = (int)Math.Truncate((double)currentAnimatorStateInfo.normalizedTime);
					this.currentLoopProgress.Value = currentAnimatorStateInfo.normalizedTime - (float)this.loopCount.Value;
				}
			}
		}

		// Token: 0x04002406 RID: 9222
		[Tooltip("The target.")]
		[CheckForComponent(typeof(Animator))]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002407 RID: 9223
		[RequiredField]
		[Tooltip("The layer's index")]
		public FsmInt layerIndex;

		// Token: 0x04002408 RID: 9224
		[ActionSection("Results")]
		[Tooltip("The layer's name.")]
		[UIHint(UIHint.Variable)]
		public FsmString name;

		// Token: 0x04002409 RID: 9225
		[UIHint(UIHint.Variable)]
		[Tooltip("The layer's name Hash. Obsolete in Unity 5, use fullPathHash or shortPathHash instead, nameHash will be the same as shortNameHash for legacy")]
		public FsmInt nameHash;

		// Token: 0x0400240A RID: 9226
		[Tooltip("The full path hash for this state.")]
		[UIHint(UIHint.Variable)]
		public FsmInt fullPathHash;

		// Token: 0x0400240B RID: 9227
		[UIHint(UIHint.Variable)]
		[Tooltip("The name Hash. Doest not include the parent layer's name")]
		public FsmInt shortPathHash;

		// Token: 0x0400240C RID: 9228
		[Tooltip("The layer's tag hash")]
		[UIHint(UIHint.Variable)]
		public FsmInt tagHash;

		// Token: 0x0400240D RID: 9229
		[Tooltip("Is the state looping. All animations in the state must be looping")]
		[UIHint(UIHint.Variable)]
		public FsmBool isStateLooping;

		// Token: 0x0400240E RID: 9230
		[Tooltip("The Current duration of the state. In seconds, can vary when the State contains a Blend Tree ")]
		[UIHint(UIHint.Variable)]
		public FsmFloat length;

		// Token: 0x0400240F RID: 9231
		[UIHint(UIHint.Variable)]
		[Tooltip("The integer part is the number of time a state has been looped. The fractional part is the % (0-1) of progress in the current loop")]
		public FsmFloat normalizedTime;

		// Token: 0x04002410 RID: 9232
		[UIHint(UIHint.Variable)]
		[Tooltip("The integer part is the number of time a state has been looped. This is extracted from the normalizedTime")]
		public FsmInt loopCount;

		// Token: 0x04002411 RID: 9233
		[UIHint(UIHint.Variable)]
		[Tooltip("The progress in the current loop. This is extracted from the normalizedTime")]
		public FsmFloat currentLoopProgress;

		// Token: 0x04002412 RID: 9234
		private Animator _animator;
	}
}
