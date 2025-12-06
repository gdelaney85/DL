using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006FC RID: 1788
	[ActionCategory(ActionCategory.Input)]
	[Tooltip("Sends an Event when the specified Mouse Button is pressed. Optionally store the button state in a bool variable.")]
	public class GetMouseButtonDown : FsmStateAction
	{
		// Token: 0x060037B2 RID: 14258 RVA: 0x000F0A80 File Offset: 0x000EEC80
		public override void Reset()
		{
			this.button = MouseButton.Left;
			this.sendEvent = null;
			this.storeResult = null;
			this.inUpdateOnly = true;
		}

		// Token: 0x060037B3 RID: 14259 RVA: 0x000F0AA0 File Offset: 0x000EECA0
		public override void OnEnter()
		{
			if (!this.inUpdateOnly)
			{
				this.DoGetMouseButtonDown();
			}
		}

		// Token: 0x060037B4 RID: 14260 RVA: 0x000F0AB4 File Offset: 0x000EECB4
		public override void OnUpdate()
		{
			this.DoGetMouseButtonDown();
		}

		// Token: 0x060037B5 RID: 14261 RVA: 0x000F0ABC File Offset: 0x000EECBC
		private void DoGetMouseButtonDown()
		{
			bool mouseButtonDown = Input.GetMouseButtonDown((int)this.button);
			if (mouseButtonDown)
			{
				base.Fsm.Event(this.sendEvent);
			}
			this.storeResult.Value = mouseButtonDown;
		}

		// Token: 0x04002906 RID: 10502
		[RequiredField]
		[Tooltip("The mouse button to test.")]
		public MouseButton button;

		// Token: 0x04002907 RID: 10503
		[Tooltip("Event to send if the mouse button is down.")]
		public FsmEvent sendEvent;

		// Token: 0x04002908 RID: 10504
		[UIHint(UIHint.Variable)]
		[Tooltip("Store the button state in a Bool Variable.")]
		public FsmBool storeResult;

		// Token: 0x04002909 RID: 10505
		[Tooltip("Uncheck to run when entering the state.")]
		public bool inUpdateOnly;
	}
}
