using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006B3 RID: 1715
	[ActionCategory(ActionCategory.GUILayout)]
	[Tooltip("GUILayout Text Field to edit a Float Variable. Optionally send an event if the text has been edited.")]
	public class GUILayoutFloatField : GUILayoutAction
	{
		// Token: 0x06003688 RID: 13960 RVA: 0x000EC814 File Offset: 0x000EAA14
		public override void Reset()
		{
			base.Reset();
			this.floatVariable = null;
			this.style = string.Empty;
			this.changedEvent = null;
		}

		// Token: 0x06003689 RID: 13961 RVA: 0x000EC848 File Offset: 0x000EAA48
		public override void OnGUI()
		{
			bool changed = GUI.changed;
			GUI.changed = false;
			if (!string.IsNullOrEmpty(this.style.Value))
			{
				this.floatVariable.Value = float.Parse(GUILayout.TextField(this.floatVariable.Value.ToString(), this.style.Value, base.LayoutOptions));
			}
			else
			{
				this.floatVariable.Value = float.Parse(GUILayout.TextField(this.floatVariable.Value.ToString(), base.LayoutOptions));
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

		// Token: 0x04002798 RID: 10136
		[Tooltip("Float Variable to show in the edit field.")]
		[UIHint(UIHint.Variable)]
		public FsmFloat floatVariable;

		// Token: 0x04002799 RID: 10137
		[Tooltip("Optional GUIStyle in the active GUISKin.")]
		public FsmString style;

		// Token: 0x0400279A RID: 10138
		[Tooltip("Optional event to send when the value changes.")]
		public FsmEvent changedEvent;
	}
}
