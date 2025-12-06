using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006B4 RID: 1716
	[ActionCategory(ActionCategory.GUILayout)]
	[Tooltip("GUILayout Label for a Float Variable.")]
	public class GUILayoutFloatLabel : GUILayoutAction
	{
		// Token: 0x0600368B RID: 13963 RVA: 0x000EC91C File Offset: 0x000EAB1C
		public override void Reset()
		{
			base.Reset();
			this.prefix = string.Empty;
			this.style = string.Empty;
			this.floatVariable = null;
		}

		// Token: 0x0600368C RID: 13964 RVA: 0x000EC94C File Offset: 0x000EAB4C
		public override void OnGUI()
		{
			if (string.IsNullOrEmpty(this.style.Value))
			{
				GUILayout.Label(new GUIContent(this.prefix.Value + this.floatVariable.Value), base.LayoutOptions);
			}
			else
			{
				GUILayout.Label(new GUIContent(this.prefix.Value + this.floatVariable.Value), this.style.Value, base.LayoutOptions);
			}
		}

		// Token: 0x0400279B RID: 10139
		[Tooltip("Text to put before the float variable.")]
		public FsmString prefix;

		// Token: 0x0400279C RID: 10140
		[Tooltip("Float variable to display.")]
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmFloat floatVariable;

		// Token: 0x0400279D RID: 10141
		[Tooltip("Optional GUIStyle in the active GUISKin.")]
		public FsmString style;
	}
}
