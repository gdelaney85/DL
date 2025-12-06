using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006A9 RID: 1705
	[ActionCategory(ActionCategory.GUILayout)]
	[Tooltip("GUILayout Box.")]
	public class GUILayoutBox : GUILayoutAction
	{
		// Token: 0x0600366B RID: 13931 RVA: 0x000EC3D4 File Offset: 0x000EA5D4
		public override void Reset()
		{
			base.Reset();
			this.text = string.Empty;
			this.image = null;
			this.tooltip = string.Empty;
			this.style = string.Empty;
		}

		// Token: 0x0600366C RID: 13932 RVA: 0x000EC414 File Offset: 0x000EA614
		public override void OnGUI()
		{
			if (string.IsNullOrEmpty(this.style.Value))
			{
				GUILayout.Box(new GUIContent(this.text.Value, this.image.Value, this.tooltip.Value), base.LayoutOptions);
			}
			else
			{
				GUILayout.Box(new GUIContent(this.text.Value, this.image.Value, this.tooltip.Value), this.style.Value, base.LayoutOptions);
			}
		}

		// Token: 0x04002782 RID: 10114
		[Tooltip("Image to display in the Box.")]
		public FsmTexture image;

		// Token: 0x04002783 RID: 10115
		[Tooltip("Text to display in the Box.")]
		public FsmString text;

		// Token: 0x04002784 RID: 10116
		[Tooltip("Optional Tooltip string.")]
		public FsmString tooltip;

		// Token: 0x04002785 RID: 10117
		[Tooltip("Optional GUIStyle in the active GUISkin.")]
		public FsmString style;
	}
}
