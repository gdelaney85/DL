using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200077D RID: 1917
	[ActionCategory(ActionCategory.Physics2D)]
	[Tooltip("Tests if a Game Object's Rigidbody 2D is sleeping.")]
	public class IsSleeping2d : ComponentAction<Rigidbody2D>
	{
		// Token: 0x060039D5 RID: 14805 RVA: 0x000F8040 File Offset: 0x000F6240
		public override void Reset()
		{
			this.gameObject = null;
			this.trueEvent = null;
			this.falseEvent = null;
			this.store = null;
			this.everyFrame = false;
		}

		// Token: 0x060039D6 RID: 14806 RVA: 0x000F8068 File Offset: 0x000F6268
		public override void OnEnter()
		{
			this.DoIsSleeping();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060039D7 RID: 14807 RVA: 0x000F8084 File Offset: 0x000F6284
		public override void OnUpdate()
		{
			this.DoIsSleeping();
		}

		// Token: 0x060039D8 RID: 14808 RVA: 0x000F808C File Offset: 0x000F628C
		private void DoIsSleeping()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (!base.UpdateCache(ownerDefaultTarget))
			{
				return;
			}
			bool flag = base.rigidbody2d.IsSleeping();
			this.store.Value = flag;
			base.Fsm.Event((!flag) ? this.falseEvent : this.trueEvent);
		}

		// Token: 0x04002B6C RID: 11116
		[CheckForComponent(typeof(Rigidbody2D))]
		[Tooltip("The GameObject with the Rigidbody2D attached")]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002B6D RID: 11117
		[Tooltip("Event sent if sleeping")]
		public FsmEvent trueEvent;

		// Token: 0x04002B6E RID: 11118
		[Tooltip("Event sent if not sleeping")]
		public FsmEvent falseEvent;

		// Token: 0x04002B6F RID: 11119
		[UIHint(UIHint.Variable)]
		[Tooltip("Store the value in a Boolean variable")]
		public FsmBool store;

		// Token: 0x04002B70 RID: 11120
		[Tooltip("Repeat every frame")]
		public bool everyFrame;
	}
}
