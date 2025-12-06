using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006BC RID: 1724
	[Tooltip("GUILayout Text Field. Optionally send an event if the text has been edited.")]
	[ActionCategory(ActionCategory.GUILayout)]
	public class GUILayoutTextField : GUILayoutAction
	{
		// Token: 0x060036A3 RID: 13987 RVA: 0x000ECF9C File Offset: 0x000EB19C
		public override void Reset()
		{
			base.Reset();
			this.text = null;
			this.maxLength = 25;
			this.style = "TextField";
			this.changedEvent = null;
		}

		// Token: 0x060036A4 RID: 13988 RVA: 0x000ECFD0 File Offset: 0x000EB1D0
		public override void OnGUI()
		{
			bool changed = GUI.changed;
			GUI.changed = false;
			this.text.Value = GUILayout.TextField(this.text.Value, this.maxLength.Value, this.style.Value, base.LayoutOptions);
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

		// Token: 0x040027B8 RID: 10168
		[UIHint(UIHint.Variable)]
		public FsmString text;

		// Token: 0x040027B9 RID: 10169
		public FsmInt maxLength;

		// Token: 0x040027BA RID: 10170
		public FsmString style;

		// Token: 0x040027BB RID: 10171
		public FsmEvent changedEvent;
	}
}
