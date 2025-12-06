using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006AC RID: 1708
	[Tooltip("GUILayout Password Field. Optionally send an event if the text has been edited.")]
	[ActionCategory(ActionCategory.GUILayout)]
	public class GUILayoutEmailField : GUILayoutAction
	{
		// Token: 0x06003674 RID: 13940 RVA: 0x000EC6D0 File Offset: 0x000EA8D0
		public override void Reset()
		{
			this.text = null;
			this.maxLength = 25;
			this.style = "TextField";
			this.valid = true;
			this.changedEvent = null;
		}

		// Token: 0x06003675 RID: 13941 RVA: 0x000EC70C File Offset: 0x000EA90C
		public override void OnGUI()
		{
			bool changed = GUI.changed;
			GUI.changed = false;
			this.text.Value = GUILayout.TextField(this.text.Value, this.style.Value, base.LayoutOptions);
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

		// Token: 0x04002793 RID: 10131
		[Tooltip("The email Text")]
		[UIHint(UIHint.Variable)]
		public FsmString text;

		// Token: 0x04002794 RID: 10132
		[Tooltip("The Maximum Length of the field")]
		public FsmInt maxLength;

		// Token: 0x04002795 RID: 10133
		[Tooltip("The Style of the Field")]
		public FsmString style;

		// Token: 0x04002796 RID: 10134
		[Tooltip("Event sent when field content changed")]
		public FsmEvent changedEvent;

		// Token: 0x04002797 RID: 10135
		[Tooltip("Email valid format flag")]
		public FsmBool valid;
	}
}
