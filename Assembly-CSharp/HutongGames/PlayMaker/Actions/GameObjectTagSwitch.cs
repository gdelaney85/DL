using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006CA RID: 1738
	[ActionCategory(ActionCategory.Logic)]
	[Tooltip("Sends an Event based on a Game Object's Tag.")]
	public class GameObjectTagSwitch : FsmStateAction
	{
		// Token: 0x060036DD RID: 14045 RVA: 0x000EDC80 File Offset: 0x000EBE80
		public override void Reset()
		{
			this.gameObject = null;
			this.compareTo = new FsmString[1];
			this.sendEvent = new FsmEvent[1];
			this.everyFrame = false;
		}

		// Token: 0x060036DE RID: 14046 RVA: 0x000EDCB4 File Offset: 0x000EBEB4
		public override void OnEnter()
		{
			this.DoTagSwitch();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060036DF RID: 14047 RVA: 0x000EDCD0 File Offset: 0x000EBED0
		public override void OnUpdate()
		{
			this.DoTagSwitch();
		}

		// Token: 0x060036E0 RID: 14048 RVA: 0x000EDCD8 File Offset: 0x000EBED8
		private void DoTagSwitch()
		{
			GameObject value = this.gameObject.Value;
			if (value == null)
			{
				return;
			}
			for (int i = 0; i < this.compareTo.Length; i++)
			{
				if (value.tag == this.compareTo[i].Value)
				{
					base.Fsm.Event(this.sendEvent[i]);
					return;
				}
			}
		}

		// Token: 0x040027FB RID: 10235
		[RequiredField]
		[UIHint(UIHint.Variable)]
		[Tooltip("The GameObject to test.")]
		public FsmGameObject gameObject;

		// Token: 0x040027FC RID: 10236
		[CompoundArray("Tag Switches", "Compare Tag", "Send Event")]
		[UIHint(UIHint.Tag)]
		public FsmString[] compareTo;

		// Token: 0x040027FD RID: 10237
		public FsmEvent[] sendEvent;

		// Token: 0x040027FE RID: 10238
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;
	}
}
