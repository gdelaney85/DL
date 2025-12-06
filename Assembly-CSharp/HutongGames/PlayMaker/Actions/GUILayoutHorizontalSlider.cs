using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006B5 RID: 1717
	[ActionCategory(ActionCategory.GUILayout)]
	[Tooltip("A Horizontal Slider linked to a Float Variable.")]
	public class GUILayoutHorizontalSlider : GUILayoutAction
	{
		// Token: 0x0600368E RID: 13966 RVA: 0x000EC9EC File Offset: 0x000EABEC
		public override void Reset()
		{
			base.Reset();
			this.floatVariable = null;
			this.leftValue = 0f;
			this.rightValue = 100f;
			this.changedEvent = null;
		}

		// Token: 0x0600368F RID: 13967 RVA: 0x000ECA30 File Offset: 0x000EAC30
		public override void OnGUI()
		{
			bool changed = GUI.changed;
			GUI.changed = false;
			if (this.floatVariable != null)
			{
				this.floatVariable.Value = GUILayout.HorizontalSlider(this.floatVariable.Value, this.leftValue.Value, this.rightValue.Value, base.LayoutOptions);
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

		// Token: 0x0400279E RID: 10142
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmFloat floatVariable;

		// Token: 0x0400279F RID: 10143
		[RequiredField]
		public FsmFloat leftValue;

		// Token: 0x040027A0 RID: 10144
		[RequiredField]
		public FsmFloat rightValue;

		// Token: 0x040027A1 RID: 10145
		public FsmEvent changedEvent;
	}
}
