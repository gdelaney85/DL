using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020005E2 RID: 1506
	[Tooltip("Check the current State name on a specified layer, this is more than the layer name, it holds the current state as well.")]
	[ActionCategory(ActionCategory.Animator)]
	public class GetAnimatorCurrentStateInfoIsName : FsmStateActionAnimatorBase
	{
		// Token: 0x0600332B RID: 13099 RVA: 0x000E07E0 File Offset: 0x000DE9E0
		public override void Reset()
		{
			base.Reset();
			this.gameObject = null;
			this.layerIndex = null;
			this.name = null;
			this.nameMatchEvent = null;
			this.nameDoNotMatchEvent = null;
			this.everyFrame = false;
		}

		// Token: 0x0600332C RID: 13100 RVA: 0x000E0820 File Offset: 0x000DEA20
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
			this.IsName();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600332D RID: 13101 RVA: 0x000E0890 File Offset: 0x000DEA90
		public override void OnActionUpdate()
		{
			this.IsName();
		}

		// Token: 0x0600332E RID: 13102 RVA: 0x000E0898 File Offset: 0x000DEA98
		private void IsName()
		{
			if (this._animator != null)
			{
				AnimatorStateInfo currentAnimatorStateInfo = this._animator.GetCurrentAnimatorStateInfo(this.layerIndex.Value);
				if (!this.isMatching.IsNone)
				{
					this.isMatching.Value = currentAnimatorStateInfo.IsName(this.name.Value);
				}
				if (currentAnimatorStateInfo.IsName(this.name.Value))
				{
					base.Fsm.Event(this.nameMatchEvent);
				}
				else
				{
					base.Fsm.Event(this.nameDoNotMatchEvent);
				}
			}
		}

		// Token: 0x04002413 RID: 9235
		[RequiredField]
		[Tooltip("The target. An Animator component and a PlayMakerAnimatorProxy component are required")]
		[CheckForComponent(typeof(Animator))]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002414 RID: 9236
		[Tooltip("The layer's index")]
		[RequiredField]
		public FsmInt layerIndex;

		// Token: 0x04002415 RID: 9237
		[Tooltip("The name to check the layer against.")]
		public FsmString name;

		// Token: 0x04002416 RID: 9238
		[ActionSection("Results")]
		[Tooltip("True if name matches")]
		[UIHint(UIHint.Variable)]
		public FsmBool isMatching;

		// Token: 0x04002417 RID: 9239
		[Tooltip("Event send if name matches")]
		public FsmEvent nameMatchEvent;

		// Token: 0x04002418 RID: 9240
		[Tooltip("Event send if name doesn't match")]
		public FsmEvent nameDoNotMatchEvent;

		// Token: 0x04002419 RID: 9241
		private Animator _animator;
	}
}
