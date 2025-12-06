using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020005E6 RID: 1510
	[ActionCategory(ActionCategory.Animator)]
	[Tooltip("Check the active Transition user-specified name on a specified layer.")]
	public class GetAnimatorCurrentTransitionInfoIsUserName : FsmStateActionAnimatorBase
	{
		// Token: 0x0600333F RID: 13119 RVA: 0x000E0D5C File Offset: 0x000DEF5C
		public override void Reset()
		{
			base.Reset();
			this.gameObject = null;
			this.layerIndex = null;
			this.userName = null;
			this.nameMatch = null;
			this.nameMatchEvent = null;
			this.nameDoNotMatchEvent = null;
		}

		// Token: 0x06003340 RID: 13120 RVA: 0x000E0D9C File Offset: 0x000DEF9C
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

		// Token: 0x06003341 RID: 13121 RVA: 0x000E0E0C File Offset: 0x000DF00C
		public override void OnActionUpdate()
		{
			this.IsName();
		}

		// Token: 0x06003342 RID: 13122 RVA: 0x000E0E14 File Offset: 0x000DF014
		private void IsName()
		{
			if (this._animator != null)
			{
				bool flag = this._animator.GetAnimatorTransitionInfo(this.layerIndex.Value).IsUserName(this.userName.Value);
				if (!this.nameMatch.IsNone)
				{
					this.nameMatch.Value = flag;
				}
				if (flag)
				{
					base.Fsm.Event(this.nameMatchEvent);
				}
				else
				{
					base.Fsm.Event(this.nameDoNotMatchEvent);
				}
			}
		}

		// Token: 0x0400242F RID: 9263
		[CheckForComponent(typeof(Animator))]
		[Tooltip("The target. An Animator component is required")]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002430 RID: 9264
		[Tooltip("The layer's index")]
		[RequiredField]
		public FsmInt layerIndex;

		// Token: 0x04002431 RID: 9265
		[Tooltip("The user-specified name to check the transition against.")]
		public FsmString userName;

		// Token: 0x04002432 RID: 9266
		[ActionSection("Results")]
		[UIHint(UIHint.Variable)]
		[Tooltip("True if name matches")]
		public FsmBool nameMatch;

		// Token: 0x04002433 RID: 9267
		[Tooltip("Event send if name matches")]
		public FsmEvent nameMatchEvent;

		// Token: 0x04002434 RID: 9268
		[Tooltip("Event send if name doesn't match")]
		public FsmEvent nameDoNotMatchEvent;

		// Token: 0x04002435 RID: 9269
		private Animator _animator;
	}
}
