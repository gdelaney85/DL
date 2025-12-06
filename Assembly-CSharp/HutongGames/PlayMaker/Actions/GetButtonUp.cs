using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006D1 RID: 1745
	[Tooltip("Sends an Event when a Button is released.")]
	[ActionCategory(ActionCategory.Input)]
	public class GetButtonUp : FsmStateAction
	{
		// Token: 0x060036F6 RID: 14070 RVA: 0x000EE2C0 File Offset: 0x000EC4C0
		public override void Reset()
		{
			this.buttonName = "Fire1";
			this.sendEvent = null;
			this.storeResult = null;
		}

		// Token: 0x060036F7 RID: 14071 RVA: 0x000EE2E0 File Offset: 0x000EC4E0
		public override void OnUpdate()
		{
			bool buttonUp = Input.GetButtonUp(this.buttonName.Value);
			if (buttonUp)
			{
				base.Fsm.Event(this.sendEvent);
			}
			this.storeResult.Value = buttonUp;
		}

		// Token: 0x0400281A RID: 10266
		[Tooltip("The name of the button. Set in the Unity Input Manager.")]
		[RequiredField]
		public FsmString buttonName;

		// Token: 0x0400281B RID: 10267
		[Tooltip("Event to send if the button is released.")]
		public FsmEvent sendEvent;

		// Token: 0x0400281C RID: 10268
		[Tooltip("Set to True if the button is released.")]
		[UIHint(UIHint.Variable)]
		public FsmBool storeResult;
	}
}
