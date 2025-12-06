using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006A6 RID: 1702
	[ActionCategory(ActionCategory.GUILayout)]
	[Tooltip("GUILayout BeginHorizontal.")]
	public class GUILayoutBeginHorizontal : GUILayoutAction
	{
		// Token: 0x06003662 RID: 13922 RVA: 0x000EC1A0 File Offset: 0x000EA3A0
		public override void Reset()
		{
			base.Reset();
			this.text = string.Empty;
			this.image = null;
			this.tooltip = string.Empty;
			this.style = string.Empty;
		}

		// Token: 0x06003663 RID: 13923 RVA: 0x000EC1E0 File Offset: 0x000EA3E0
		public override void OnGUI()
		{
			GUILayout.BeginHorizontal(new GUIContent(this.text.Value, this.image.Value, this.tooltip.Value), this.style.Value, base.LayoutOptions);
		}

		// Token: 0x04002773 RID: 10099
		public FsmTexture image;

		// Token: 0x04002774 RID: 10100
		public FsmString text;

		// Token: 0x04002775 RID: 10101
		public FsmString tooltip;

		// Token: 0x04002776 RID: 10102
		public FsmString style;
	}
}
