using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020005EE RID: 1518
	[Tooltip("Returns true if the current rig is humanoid, false if it is generic. Can also sends events")]
	[ActionCategory(ActionCategory.Animator)]
	public class GetAnimatorIsHuman : FsmStateAction
	{
		// Token: 0x06003365 RID: 13157 RVA: 0x000E15A8 File Offset: 0x000DF7A8
		public override void Reset()
		{
			this.gameObject = null;
			this.isHuman = null;
			this.isHumanEvent = null;
			this.isGenericEvent = null;
		}

		// Token: 0x06003366 RID: 13158 RVA: 0x000E15C8 File Offset: 0x000DF7C8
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
			this.DoCheckIsHuman();
			base.Finish();
		}

		// Token: 0x06003367 RID: 13159 RVA: 0x000E162C File Offset: 0x000DF82C
		private void DoCheckIsHuman()
		{
			if (this._animator == null)
			{
				return;
			}
			bool flag = this._animator.isHuman;
			if (!this.isHuman.IsNone)
			{
				this.isHuman.Value = flag;
			}
			if (flag)
			{
				base.Fsm.Event(this.isHumanEvent);
			}
			else
			{
				base.Fsm.Event(this.isGenericEvent);
			}
		}

		// Token: 0x04002458 RID: 9304
		[Tooltip("The Target. An Animator component is required")]
		[RequiredField]
		[CheckForComponent(typeof(Animator))]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002459 RID: 9305
		[Tooltip("True if the current rig is humanoid, False if it is generic")]
		[ActionSection("Results")]
		[UIHint(UIHint.Variable)]
		public FsmBool isHuman;

		// Token: 0x0400245A RID: 9306
		[Tooltip("Event send if rig is humanoid")]
		public FsmEvent isHumanEvent;

		// Token: 0x0400245B RID: 9307
		[Tooltip("Event send if rig is generic")]
		public FsmEvent isGenericEvent;

		// Token: 0x0400245C RID: 9308
		private Animator _animator;
	}
}
