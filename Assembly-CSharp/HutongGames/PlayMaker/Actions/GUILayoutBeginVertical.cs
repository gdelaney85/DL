using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006A8 RID: 1704
	[ActionCategory(ActionCategory.GUILayout)]
	[Tooltip("Begins a vertical control group. The group must be closed with GUILayoutEndVertical action.")]
	public class GUILayoutBeginVertical : GUILayoutAction
	{
		// Token: 0x06003668 RID: 13928 RVA: 0x000EC33C File Offset: 0x000EA53C
		public override void Reset()
		{
			base.Reset();
			this.text = string.Empty;
			this.image = null;
			this.tooltip = string.Empty;
			this.style = string.Empty;
		}

		// Token: 0x06003669 RID: 13929 RVA: 0x000EC37C File Offset: 0x000EA57C
		public override void OnGUI()
		{
			GUILayout.BeginVertical(new GUIContent(this.text.Value, this.image.Value, this.tooltip.Value), this.style.Value, base.LayoutOptions);
		}

		// Token: 0x0400277E RID: 10110
		public FsmTexture image;

		// Token: 0x0400277F RID: 10111
		public FsmString text;

		// Token: 0x04002780 RID: 10112
		public FsmString tooltip;

		// Token: 0x04002781 RID: 10113
		public FsmString style;
	}
}
