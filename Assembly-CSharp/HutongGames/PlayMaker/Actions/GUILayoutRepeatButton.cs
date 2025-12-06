using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006BA RID: 1722
	[Tooltip("GUILayout Repeat Button. Sends an Event while pressed. Optionally store the button state in a Bool Variable.")]
	[ActionCategory(ActionCategory.GUILayout)]
	public class GUILayoutRepeatButton : GUILayoutAction
	{
		// Token: 0x0600369D RID: 13981 RVA: 0x000ECE4C File Offset: 0x000EB04C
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

		// Token: 0x0600369E RID: 13982 RVA: 0x000ECEA4 File Offset: 0x000EB0A4
		public override void OnGUI()
		{
			bool flag;
			if (string.IsNullOrEmpty(this.style.Value))
			{
				flag = GUILayout.RepeatButton(new GUIContent(this.text.Value, this.image.Value, this.tooltip.Value), base.LayoutOptions);
			}
			else
			{
				flag = GUILayout.RepeatButton(new GUIContent(this.text.Value, this.image.Value, this.tooltip.Value), this.style.Value, base.LayoutOptions);
			}
			if (flag)
			{
				base.Fsm.Event(this.sendEvent);
			}
			this.storeButtonState.Value = flag;
		}

		// Token: 0x040027B1 RID: 10161
		public FsmEvent sendEvent;

		// Token: 0x040027B2 RID: 10162
		[UIHint(UIHint.Variable)]
		public FsmBool storeButtonState;

		// Token: 0x040027B3 RID: 10163
		public FsmTexture image;

		// Token: 0x040027B4 RID: 10164
		public FsmString text;

		// Token: 0x040027B5 RID: 10165
		public FsmString tooltip;

		// Token: 0x040027B6 RID: 10166
		public FsmString style;
	}
}
