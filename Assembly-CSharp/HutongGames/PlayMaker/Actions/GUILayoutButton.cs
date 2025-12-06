using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006AA RID: 1706
	[ActionCategory(ActionCategory.GUILayout)]
	[Tooltip("GUILayout Button. Sends an Event when pressed. Optionally stores the button state in a Bool Variable.")]
	public class GUILayoutButton : GUILayoutAction
	{
		// Token: 0x0600366E RID: 13934 RVA: 0x000EC4B8 File Offset: 0x000EA6B8
		public override void Reset()
		{
			base.Reset();
			this.sendEvent = null;
			this.storeButtonState = null;
			this.text = string.Empty;
			this.image = null;
			this.tooltip = string.Empty;
			this.style = string.Empty;
		}

		// Token: 0x0600366F RID: 13935 RVA: 0x000EC510 File Offset: 0x000EA710
		public override void OnGUI()
		{
			bool flag;
			if (string.IsNullOrEmpty(this.style.Value))
			{
				flag = GUILayout.Button(new GUIContent(this.text.Value, this.image.Value, this.tooltip.Value), base.LayoutOptions);
			}
			else
			{
				flag = GUILayout.Button(new GUIContent(this.text.Value, this.image.Value, this.tooltip.Value), this.style.Value, base.LayoutOptions);
			}
			if (flag)
			{
				base.Fsm.Event(this.sendEvent);
			}
			if (this.storeButtonState != null)
			{
				this.storeButtonState.Value = flag;
			}
		}

		// Token: 0x04002786 RID: 10118
		public FsmEvent sendEvent;

		// Token: 0x04002787 RID: 10119
		[UIHint(UIHint.Variable)]
		public FsmBool storeButtonState;

		// Token: 0x04002788 RID: 10120
		public FsmTexture image;

		// Token: 0x04002789 RID: 10121
		public FsmString text;

		// Token: 0x0400278A RID: 10122
		public FsmString tooltip;

		// Token: 0x0400278B RID: 10123
		public FsmString style;
	}
}
