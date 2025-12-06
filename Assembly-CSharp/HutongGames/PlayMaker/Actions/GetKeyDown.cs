using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006F2 RID: 1778
	[ActionCategory(ActionCategory.Input)]
	[Tooltip("Sends an Event when a Key is pressed.")]
	public class GetKeyDown : FsmStateAction
	{
		// Token: 0x0600378D RID: 14221 RVA: 0x000F0418 File Offset: 0x000EE618
		public override void Reset()
		{
			this.sendEvent = null;
			this.key = KeyCode.None;
			this.storeResult = null;
		}

		// Token: 0x0600378E RID: 14222 RVA: 0x000F0430 File Offset: 0x000EE630
		public override void OnUpdate()
		{
			bool keyDown = Input.GetKeyDown(this.key);
			if (keyDown)
			{
				base.Fsm.Event(this.sendEvent);
			}
			this.storeResult.Value = keyDown;
		}

		// Token: 0x040028E7 RID: 10471
		[RequiredField]
		public KeyCode key;

		// Token: 0x040028E8 RID: 10472
		public FsmEvent sendEvent;

		// Token: 0x040028E9 RID: 10473
		[UIHint(UIHint.Variable)]
		public FsmBool storeResult;
	}
}
