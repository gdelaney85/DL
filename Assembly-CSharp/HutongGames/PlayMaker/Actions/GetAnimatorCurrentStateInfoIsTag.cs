using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020005E3 RID: 1507
	[Tooltip("Does tag match the tag of the active state in the statemachine")]
	[ActionCategory(ActionCategory.Animator)]
	public class GetAnimatorCurrentStateInfoIsTag : FsmStateActionAnimatorBase
	{
		// Token: 0x06003330 RID: 13104 RVA: 0x000E0940 File Offset: 0x000DEB40
		public override void Reset()
		{
			base.Reset();
			this.gameObject = null;
			this.layerIndex = null;
			this.tag = null;
			this.tagMatch = null;
			this.tagMatchEvent = null;
			this.tagDoNotMatchEvent = null;
			this.everyFrame = false;
		}

		// Token: 0x06003331 RID: 13105 RVA: 0x000E097C File Offset: 0x000DEB7C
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
			this.IsTag();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003332 RID: 13106 RVA: 0x000E09EC File Offset: 0x000DEBEC
		public override void OnActionUpdate()
		{
			this.IsTag();
		}

		// Token: 0x06003333 RID: 13107 RVA: 0x000E09F4 File Offset: 0x000DEBF4
		private void IsTag()
		{
			if (this._animator != null)
			{
				if (this._animator.GetCurrentAnimatorStateInfo(this.layerIndex.Value).IsTag(this.tag.Value))
				{
					this.tagMatch.Value = true;
					base.Fsm.Event(this.tagMatchEvent);
				}
				else
				{
					this.tagMatch.Value = false;
					base.Fsm.Event(this.tagDoNotMatchEvent);
				}
			}
		}

		// Token: 0x0400241A RID: 9242
		[RequiredField]
		[CheckForComponent(typeof(Animator))]
		[Tooltip("The target. An Animator component is required")]
		public FsmOwnerDefault gameObject;

		// Token: 0x0400241B RID: 9243
		[Tooltip("The layer's index")]
		[RequiredField]
		public FsmInt layerIndex;

		// Token: 0x0400241C RID: 9244
		[Tooltip("The tag to check the layer against.")]
		public FsmString tag;

		// Token: 0x0400241D RID: 9245
		[UIHint(UIHint.Variable)]
		[ActionSection("Results")]
		[Tooltip("True if tag matches")]
		public FsmBool tagMatch;

		// Token: 0x0400241E RID: 9246
		[Tooltip("Event send if tag matches")]
		public FsmEvent tagMatchEvent;

		// Token: 0x0400241F RID: 9247
		[Tooltip("Event send if tag matches")]
		public FsmEvent tagDoNotMatchEvent;

		// Token: 0x04002420 RID: 9248
		private Animator _animator;
	}
}
