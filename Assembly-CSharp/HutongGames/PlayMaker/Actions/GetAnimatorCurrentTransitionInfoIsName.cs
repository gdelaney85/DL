using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020005E5 RID: 1509
	[Tooltip("Check the active Transition name on a specified layer. Format is 'CURRENT_STATE -> NEXT_STATE'.")]
	[ActionCategory(ActionCategory.Animator)]
	public class GetAnimatorCurrentTransitionInfoIsName : FsmStateActionAnimatorBase
	{
		// Token: 0x0600333A RID: 13114 RVA: 0x000E0C10 File Offset: 0x000DEE10
		public override void Reset()
		{
			base.Reset();
			this.gameObject = null;
			this.layerIndex = null;
			this.name = null;
			this.nameMatch = null;
			this.nameMatchEvent = null;
			this.nameDoNotMatchEvent = null;
		}

		// Token: 0x0600333B RID: 13115 RVA: 0x000E0C50 File Offset: 0x000DEE50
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

		// Token: 0x0600333C RID: 13116 RVA: 0x000E0CC0 File Offset: 0x000DEEC0
		public override void OnActionUpdate()
		{
			this.IsName();
		}

		// Token: 0x0600333D RID: 13117 RVA: 0x000E0CC8 File Offset: 0x000DEEC8
		private void IsName()
		{
			if (this._animator != null)
			{
				if (this._animator.GetAnimatorTransitionInfo(this.layerIndex.Value).IsName(this.name.Value))
				{
					this.nameMatch.Value = true;
					base.Fsm.Event(this.nameMatchEvent);
				}
				else
				{
					this.nameMatch.Value = false;
					base.Fsm.Event(this.nameDoNotMatchEvent);
				}
			}
		}

		// Token: 0x04002428 RID: 9256
		[RequiredField]
		[Tooltip("The target. An Animator component is required")]
		[CheckForComponent(typeof(Animator))]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002429 RID: 9257
		[Tooltip("The layer's index")]
		[RequiredField]
		public FsmInt layerIndex;

		// Token: 0x0400242A RID: 9258
		[Tooltip("The name to check the transition against.")]
		public FsmString name;

		// Token: 0x0400242B RID: 9259
		[UIHint(UIHint.Variable)]
		[Tooltip("True if name matches")]
		[ActionSection("Results")]
		public FsmBool nameMatch;

		// Token: 0x0400242C RID: 9260
		[Tooltip("Event send if name matches")]
		public FsmEvent nameMatchEvent;

		// Token: 0x0400242D RID: 9261
		[Tooltip("Event send if name doesn't match")]
		public FsmEvent nameDoNotMatchEvent;

		// Token: 0x0400242E RID: 9262
		private Animator _animator;
	}
}
