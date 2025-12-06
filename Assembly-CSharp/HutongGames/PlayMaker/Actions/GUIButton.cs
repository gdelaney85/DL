using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200069D RID: 1693
	[Tooltip("GUI button. Sends an Event when pressed. Optionally store the button state in a Bool Variable.")]
	[ActionCategory(ActionCategory.GUI)]
	public class GUIButton : GUIContentAction
	{
		// Token: 0x06003645 RID: 13893 RVA: 0x000EB83C File Offset: 0x000E9A3C
		public override void Reset()
		{
			base.Reset();
			this.sendEvent = null;
			this.storeButtonState = null;
			this.style = "Button";
		}

		// Token: 0x06003646 RID: 13894 RVA: 0x000EB870 File Offset: 0x000E9A70
		public override void OnGUI()
		{
			base.OnGUI();
			bool value = false;
			if (GUI.Button(this.rect, this.content, this.style.Value))
			{
				base.Fsm.Event(this.sendEvent);
				value = true;
			}
			if (this.storeButtonState != null)
			{
				this.storeButtonState.Value = value;
			}
		}

		// Token: 0x0400274B RID: 10059
		public FsmEvent sendEvent;

		// Token: 0x0400274C RID: 10060
		[UIHint(UIHint.Variable)]
		public FsmBool storeButtonState;
	}
}
