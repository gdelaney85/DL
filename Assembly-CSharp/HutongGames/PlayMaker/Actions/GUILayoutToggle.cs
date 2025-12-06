using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006BE RID: 1726
	[Tooltip("Makes an on/off Toggle Button and stores the button state in a Bool Variable.")]
	[ActionCategory(ActionCategory.GUILayout)]
	public class GUILayoutToggle : GUILayoutAction
	{
		// Token: 0x060036A9 RID: 13993 RVA: 0x000ED104 File Offset: 0x000EB304
		public override void Reset()
		{
			base.Reset();
			this.storeButtonState = null;
			this.text = string.Empty;
			this.image = null;
			this.tooltip = string.Empty;
			this.style = "Toggle";
			this.changedEvent = null;
		}

		// Token: 0x060036AA RID: 13994 RVA: 0x000ED15C File Offset: 0x000EB35C
		public override void OnGUI()
		{
			bool changed = GUI.changed;
			GUI.changed = false;
			this.storeButtonState.Value = GUILayout.Toggle(this.storeButtonState.Value, new GUIContent(this.text.Value, this.image.Value, this.tooltip.Value), this.style.Value, base.LayoutOptions);
			if (GUI.changed)
			{
				base.Fsm.Event(this.changedEvent);
				GUIUtility.ExitGUI();
			}
			else
			{
				GUI.changed = changed;
			}
		}

		// Token: 0x040027BE RID: 10174
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmBool storeButtonState;

		// Token: 0x040027BF RID: 10175
		public FsmTexture image;

		// Token: 0x040027C0 RID: 10176
		public FsmString text;

		// Token: 0x040027C1 RID: 10177
		public FsmString tooltip;

		// Token: 0x040027C2 RID: 10178
		public FsmString style;

		// Token: 0x040027C3 RID: 10179
		public FsmEvent changedEvent;
	}
}
