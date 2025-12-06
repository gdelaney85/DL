using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006B6 RID: 1718
	[ActionCategory(ActionCategory.GUILayout)]
	[Tooltip("GUILayout Text Field to edit an Int Variable. Optionally send an event if the text has been edited.")]
	public class GUILayoutIntField : GUILayoutAction
	{
		// Token: 0x06003691 RID: 13969 RVA: 0x000ECAC0 File Offset: 0x000EACC0
		public override void Reset()
		{
			base.Reset();
			this.intVariable = null;
			this.style = string.Empty;
			this.changedEvent = null;
		}

		// Token: 0x06003692 RID: 13970 RVA: 0x000ECAF4 File Offset: 0x000EACF4
		public override void OnGUI()
		{
			bool changed = GUI.changed;
			GUI.changed = false;
			if (!string.IsNullOrEmpty(this.style.Value))
			{
				this.intVariable.Value = int.Parse(GUILayout.TextField(this.intVariable.Value.ToString(), this.style.Value, base.LayoutOptions));
			}
			else
			{
				this.intVariable.Value = int.Parse(GUILayout.TextField(this.intVariable.Value.ToString(), base.LayoutOptions));
			}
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

		// Token: 0x040027A2 RID: 10146
		[Tooltip("Int Variable to show in the edit field.")]
		[UIHint(UIHint.Variable)]
		public FsmInt intVariable;

		// Token: 0x040027A3 RID: 10147
		[Tooltip("Optional GUIStyle in the active GUISKin.")]
		public FsmString style;

		// Token: 0x040027A4 RID: 10148
		[Tooltip("Optional event to send when the value changes.")]
		public FsmEvent changedEvent;
	}
}
