using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000611 RID: 1553
	[ActionCategory(ActionCategory.Input)]
	[Tooltip("Sends an Event when the user hits any Key or Mouse Button.")]
	public class AnyKey : FsmStateAction
	{
		// Token: 0x0600340A RID: 13322 RVA: 0x000E3BA0 File Offset: 0x000E1DA0
		public override void Reset()
		{
			this.sendEvent = null;
		}

		// Token: 0x0600340B RID: 13323 RVA: 0x000E3BAC File Offset: 0x000E1DAC
		public override void OnUpdate()
		{
			if (Input.anyKeyDown)
			{
				base.Fsm.Event(this.sendEvent);
			}
		}

		// Token: 0x04002506 RID: 9478
		[RequiredField]
		[Tooltip("Event to send when any Key or Mouse Button is pressed.")]
		public FsmEvent sendEvent;
	}
}
