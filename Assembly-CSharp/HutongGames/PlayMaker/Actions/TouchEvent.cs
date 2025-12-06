using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000847 RID: 2119
	[Tooltip("Sends events based on Touch Phases. Optionally filter by a fingerID.")]
	[ActionCategory(ActionCategory.Device)]
	public class TouchEvent : FsmStateAction
	{
		// Token: 0x06003D72 RID: 15730 RVA: 0x00104EEC File Offset: 0x001030EC
		public override void Reset()
		{
			this.fingerId = new FsmInt
			{
				UseVariable = true
			};
			this.storeFingerId = null;
		}

		// Token: 0x06003D73 RID: 15731 RVA: 0x00104F14 File Offset: 0x00103114
		public override void OnUpdate()
		{
			if (Input.touchCount > 0)
			{
				foreach (Touch touch in Input.touches)
				{
					if ((this.fingerId.IsNone || touch.fingerId == this.fingerId.Value) && touch.phase == this.touchPhase)
					{
						this.storeFingerId.Value = touch.fingerId;
						base.Fsm.Event(this.sendEvent);
					}
				}
			}
		}

		// Token: 0x04002F17 RID: 12055
		public FsmInt fingerId;

		// Token: 0x04002F18 RID: 12056
		public TouchPhase touchPhase;

		// Token: 0x04002F19 RID: 12057
		public FsmEvent sendEvent;

		// Token: 0x04002F1A RID: 12058
		[UIHint(UIHint.Variable)]
		public FsmInt storeFingerId;
	}
}
