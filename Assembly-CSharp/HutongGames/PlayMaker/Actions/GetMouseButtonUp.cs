using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006FD RID: 1789
	[Tooltip("Sends an Event when the specified Mouse Button is released. Optionally store the button state in a bool variable.")]
	[ActionCategory(ActionCategory.Input)]
	public class GetMouseButtonUp : FsmStateAction
	{
		// Token: 0x060037B7 RID: 14263 RVA: 0x000F0B00 File Offset: 0x000EED00
		public override void Reset()
		{
			this.button = MouseButton.Left;
			this.sendEvent = null;
			this.storeResult = null;
			this.inUpdateOnly = true;
		}

		// Token: 0x060037B8 RID: 14264 RVA: 0x000F0B20 File Offset: 0x000EED20
		public override void OnEnter()
		{
			if (!this.inUpdateOnly)
			{
				this.DoGetMouseButtonUp();
			}
		}

		// Token: 0x060037B9 RID: 14265 RVA: 0x000F0B34 File Offset: 0x000EED34
		public override void OnUpdate()
		{
			this.DoGetMouseButtonUp();
		}

		// Token: 0x060037BA RID: 14266 RVA: 0x000F0B3C File Offset: 0x000EED3C
		public void DoGetMouseButtonUp()
		{
			bool mouseButtonUp = Input.GetMouseButtonUp((int)this.button);
			if (mouseButtonUp)
			{
				base.Fsm.Event(this.sendEvent);
			}
			this.storeResult.Value = mouseButtonUp;
		}

		// Token: 0x0400290A RID: 10506
		[Tooltip("The mouse button to test.")]
		[RequiredField]
		public MouseButton button;

		// Token: 0x0400290B RID: 10507
		[Tooltip("Event to send if the mouse button is down.")]
		public FsmEvent sendEvent;

		// Token: 0x0400290C RID: 10508
		[Tooltip("Store the pressed state in a Bool Variable.")]
		[UIHint(UIHint.Variable)]
		public FsmBool storeResult;

		// Token: 0x0400290D RID: 10509
		[Tooltip("Uncheck to run when entering the state.")]
		public bool inUpdateOnly;
	}
}
