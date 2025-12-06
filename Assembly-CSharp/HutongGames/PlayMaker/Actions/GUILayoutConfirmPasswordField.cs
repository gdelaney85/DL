using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006AB RID: 1707
	[Tooltip("GUILayout Password Field. Optionally send an event if the text has been edited.")]
	[ActionCategory(ActionCategory.GUILayout)]
	public class GUILayoutConfirmPasswordField : GUILayoutAction
	{
		// Token: 0x06003671 RID: 13937 RVA: 0x000EC5E4 File Offset: 0x000EA7E4
		public override void Reset()
		{
			this.text = null;
			this.maxLength = 25;
			this.style = "TextField";
			this.mask = "*";
			this.changedEvent = null;
			this.confirm = false;
			this.password = null;
		}

		// Token: 0x06003672 RID: 13938 RVA: 0x000EC640 File Offset: 0x000EA840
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

		// Token: 0x0400278C RID: 10124
		[UIHint(UIHint.Variable)]
		[Tooltip("The password Text")]
		public FsmString text;

		// Token: 0x0400278D RID: 10125
		[Tooltip("The Maximum Length of the field")]
		public FsmInt maxLength;

		// Token: 0x0400278E RID: 10126
		[Tooltip("The Style of the Field")]
		public FsmString style;

		// Token: 0x0400278F RID: 10127
		[Tooltip("Event sent when field content changed")]
		public FsmEvent changedEvent;

		// Token: 0x04002790 RID: 10128
		[Tooltip("Replacement character to hide the password")]
		public FsmString mask;

		// Token: 0x04002791 RID: 10129
		[Tooltip("GUILayout Password Field. Optionally send an event if the text has been edited.")]
		public FsmBool confirm;

		// Token: 0x04002792 RID: 10130
		[Tooltip("Confirmation content")]
		public FsmString password;
	}
}
