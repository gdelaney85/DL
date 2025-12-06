using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200077B RID: 1915
	[ActionCategory(ActionCategory.Physics2D)]
	[Tooltip("Should the rigidbody2D be prevented from rotating?")]
	[Obsolete("This action is obsolete; use Constraints instead.")]
	public class IsFixedAngle2d : ComponentAction<Rigidbody2D>
	{
		// Token: 0x060039CB RID: 14795 RVA: 0x000F7EC8 File Offset: 0x000F60C8
		public override void Reset()
		{
			this.gameObject = null;
			this.trueEvent = null;
			this.falseEvent = null;
			this.store = null;
			this.everyFrame = false;
		}

		// Token: 0x060039CC RID: 14796 RVA: 0x000F7EF0 File Offset: 0x000F60F0
		public override void OnEnter()
		{
			this.DoIsFixedAngle();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060039CD RID: 14797 RVA: 0x000F7F0C File Offset: 0x000F610C
		public override void OnUpdate()
		{
			this.DoIsFixedAngle();
		}

		// Token: 0x060039CE RID: 14798 RVA: 0x000F7F14 File Offset: 0x000F6114
		private void DoIsFixedAngle()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (!base.UpdateCache(ownerDefaultTarget))
			{
				return;
			}
			bool fixedAngle = base.rigidbody2d.fixedAngle;
			this.store.Value = fixedAngle;
			base.Fsm.Event((!fixedAngle) ? this.falseEvent : this.trueEvent);
		}

		// Token: 0x04002B62 RID: 11106
		[Tooltip("The GameObject with the Rigidbody2D attached")]
		[RequiredField]
		[CheckForComponent(typeof(Rigidbody2D))]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002B63 RID: 11107
		[Tooltip("Event sent if the Rigidbody2D does have fixed angle")]
		public FsmEvent trueEvent;

		// Token: 0x04002B64 RID: 11108
		[Tooltip("Event sent if the Rigidbody2D doesn't have fixed angle")]
		public FsmEvent falseEvent;

		// Token: 0x04002B65 RID: 11109
		[UIHint(UIHint.Variable)]
		[Tooltip("Store the fixedAngle flag")]
		public FsmBool store;

		// Token: 0x04002B66 RID: 11110
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;
	}
}
