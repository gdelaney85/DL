using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006B7 RID: 1719
	[ActionCategory(ActionCategory.GUILayout)]
	[Tooltip("GUILayout Label for an Int Variable.")]
	public class GUILayoutIntLabel : GUILayoutAction
	{
		// Token: 0x06003694 RID: 13972 RVA: 0x000ECBC8 File Offset: 0x000EADC8
		public override void Reset()
		{
			base.Reset();
			this.prefix = string.Empty;
			this.style = string.Empty;
			this.intVariable = null;
		}

		// Token: 0x06003695 RID: 13973 RVA: 0x000ECBF8 File Offset: 0x000EADF8
		public override void OnGUI()
		{
			if (string.IsNullOrEmpty(this.style.Value))
			{
				GUILayout.Label(new GUIContent(this.prefix.Value + this.intVariable.Value), base.LayoutOptions);
			}
			else
			{
				GUILayout.Label(new GUIContent(this.prefix.Value + this.intVariable.Value), this.style.Value, base.LayoutOptions);
			}
		}

		// Token: 0x040027A5 RID: 10149
		[Tooltip("Text to put before the int variable.")]
		public FsmString prefix;

		// Token: 0x040027A6 RID: 10150
		[Tooltip("Int variable to display.")]
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmInt intVariable;

		// Token: 0x040027A7 RID: 10151
		[Tooltip("Optional GUIStyle in the active GUISKin.")]
		public FsmString style;
	}
}
