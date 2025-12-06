using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006B9 RID: 1721
	[Tooltip("GUILayout Password Field. Optionally send an event if the text has been edited.")]
	[ActionCategory(ActionCategory.GUILayout)]
	public class GUILayoutPasswordField : GUILayoutAction
	{
		// Token: 0x0600369A RID: 13978 RVA: 0x000ECD7C File Offset: 0x000EAF7C
		public override void Reset()
		{
			this.text = null;
			this.maxLength = 25;
			this.style = "TextField";
			this.mask = "*";
			this.changedEvent = null;
		}

		// Token: 0x0600369B RID: 13979 RVA: 0x000ECDBC File Offset: 0x000EAFBC
		public override void OnGUI()
		{
			bool changed = GUI.changed;
			GUI.changed = false;
			this.text.Value = GUILayout.PasswordField(this.text.Value, this.mask.Value[0], this.style.Value, base.LayoutOptions);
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

		// Token: 0x040027AC RID: 10156
		[UIHint(UIHint.Variable)]
		[Tooltip("The password Text")]
		public FsmString text;

		// Token: 0x040027AD RID: 10157
		[Tooltip("The Maximum Length of the field")]
		public FsmInt maxLength;

		// Token: 0x040027AE RID: 10158
		[Tooltip("The Style of the Field")]
		public FsmString style;

		// Token: 0x040027AF RID: 10159
		[Tooltip("Event sent when field content changed")]
		public FsmEvent changedEvent;

		// Token: 0x040027B0 RID: 10160
		[Tooltip("Replacement character to hide the password")]
		public FsmString mask;
	}
}
