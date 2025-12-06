using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020005E4 RID: 1508
	[ActionCategory(ActionCategory.Animator)]
	[Tooltip("Gets the current transition information on a specified layer. Only valid when during a transition.")]
	public class GetAnimatorCurrentTransitionInfo : FsmStateActionAnimatorBase
	{
		// Token: 0x06003335 RID: 13109 RVA: 0x000E0A88 File Offset: 0x000DEC88
		public override void Reset()
		{
			base.Reset();
			this.gameObject = null;
			this.layerIndex = null;
			this.name = null;
			this.nameHash = null;
			this.userNameHash = null;
			this.normalizedTime = null;
			this.everyFrame = false;
		}

		// Token: 0x06003336 RID: 13110 RVA: 0x000E0AC4 File Offset: 0x000DECC4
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
			this.GetTransitionInfo();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003337 RID: 13111 RVA: 0x000E0B34 File Offset: 0x000DED34
		public override void OnActionUpdate()
		{
			this.GetTransitionInfo();
		}

		// Token: 0x06003338 RID: 13112 RVA: 0x000E0B3C File Offset: 0x000DED3C
		private void GetTransitionInfo()
		{
			if (this._animator != null)
			{
				AnimatorTransitionInfo animatorTransitionInfo = this._animator.GetAnimatorTransitionInfo(this.layerIndex.Value);
				if (!this.name.IsNone)
				{
					this.name.Value = this._animator.GetLayerName(this.layerIndex.Value);
				}
				if (!this.nameHash.IsNone)
				{
					this.nameHash.Value = animatorTransitionInfo.nameHash;
				}
				if (!this.userNameHash.IsNone)
				{
					this.userNameHash.Value = animatorTransitionInfo.userNameHash;
				}
				if (!this.normalizedTime.IsNone)
				{
					this.normalizedTime.Value = animatorTransitionInfo.normalizedTime;
				}
			}
		}

		// Token: 0x04002421 RID: 9249
		[RequiredField]
		[CheckForComponent(typeof(Animator))]
		[Tooltip("The target. An Animator component is required")]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002422 RID: 9250
		[Tooltip("The layer's index")]
		[RequiredField]
		public FsmInt layerIndex;

		// Token: 0x04002423 RID: 9251
		[ActionSection("Results")]
		[UIHint(UIHint.Variable)]
		[Tooltip("The unique name of the Transition")]
		public FsmString name;

		// Token: 0x04002424 RID: 9252
		[Tooltip("The unique name of the Transition")]
		[UIHint(UIHint.Variable)]
		public FsmInt nameHash;

		// Token: 0x04002425 RID: 9253
		[UIHint(UIHint.Variable)]
		[Tooltip("The user-specidied name of the Transition")]
		public FsmInt userNameHash;

		// Token: 0x04002426 RID: 9254
		[Tooltip("Normalized time of the Transition")]
		[UIHint(UIHint.Variable)]
		public FsmFloat normalizedTime;

		// Token: 0x04002427 RID: 9255
		private Animator _animator;
	}
}
