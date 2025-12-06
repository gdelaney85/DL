using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006F3 RID: 1779
	[ActionCategory(ActionCategory.Input)]
	[Tooltip("Sends an Event when a Key is released.")]
	public class GetKeyUp : FsmStateAction
	{
		// Token: 0x06003790 RID: 14224 RVA: 0x000F0474 File Offset: 0x000EE674
		public override void Reset()
		{
			this.sendEvent = null;
			this.key = KeyCode.None;
			this.storeResult = null;
		}

		// Token: 0x06003791 RID: 14225 RVA: 0x000F048C File Offset: 0x000EE68C
		public override void OnUpdate()
		{
			bool keyUp = Input.GetKeyUp(this.key);
			if (keyUp)
			{
				base.Fsm.Event(this.sendEvent);
			}
			this.storeResult.Value = keyUp;
		}

		// Token: 0x040028EA RID: 10474
		[RequiredField]
		public KeyCode key;

		// Token: 0x040028EB RID: 10475
		public FsmEvent sendEvent;

		// Token: 0x040028EC RID: 10476
		[UIHint(UIHint.Variable)]
		public FsmBool storeResult;
	}
}
