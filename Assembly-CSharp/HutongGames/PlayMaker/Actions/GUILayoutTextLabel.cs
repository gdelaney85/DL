using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006BD RID: 1725
	[ActionCategory(ActionCategory.GUILayout)]
	[Tooltip("GUILayout Label for simple text.")]
	public class GUILayoutTextLabel : GUILayoutAction
	{
		// Token: 0x060036A6 RID: 13990 RVA: 0x000ED058 File Offset: 0x000EB258
		public override void Reset()
		{
			base.Reset();
			this.text = string.Empty;
			this.style = string.Empty;
		}

		// Token: 0x060036A7 RID: 13991 RVA: 0x000ED08C File Offset: 0x000EB28C
		public override void OnGUI()
		{
			if (string.IsNullOrEmpty(this.style.Value))
			{
				GUILayout.Label(new GUIContent(this.text.Value), base.LayoutOptions);
			}
			else
			{
				GUILayout.Label(new GUIContent(this.text.Value), this.style.Value, base.LayoutOptions);
			}
		}

		// Token: 0x040027BC RID: 10172
		[Tooltip("Text to display.")]
		public FsmString text;

		// Token: 0x040027BD RID: 10173
		[Tooltip("Optional GUIStyle in the active GUISkin.")]
		public FsmString style;
	}
}
