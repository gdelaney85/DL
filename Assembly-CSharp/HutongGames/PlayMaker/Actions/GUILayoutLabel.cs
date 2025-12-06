using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006B8 RID: 1720
	[Tooltip("GUILayout Label.")]
	[ActionCategory(ActionCategory.GUILayout)]
	public class GUILayoutLabel : GUILayoutAction
	{
		// Token: 0x06003697 RID: 13975 RVA: 0x000ECC98 File Offset: 0x000EAE98
		public override void Reset()
		{
			base.Reset();
			this.text = string.Empty;
			this.image = null;
			this.tooltip = string.Empty;
			this.style = string.Empty;
		}

		// Token: 0x06003698 RID: 13976 RVA: 0x000ECCD8 File Offset: 0x000EAED8
		public override void OnGUI()
		{
			if (string.IsNullOrEmpty(this.style.Value))
			{
				GUILayout.Label(new GUIContent(this.text.Value, this.image.Value, this.tooltip.Value), base.LayoutOptions);
			}
			else
			{
				GUILayout.Label(new GUIContent(this.text.Value, this.image.Value, this.tooltip.Value), this.style.Value, base.LayoutOptions);
			}
		}

		// Token: 0x040027A8 RID: 10152
		public FsmTexture image;

		// Token: 0x040027A9 RID: 10153
		public FsmString text;

		// Token: 0x040027AA RID: 10154
		public FsmString tooltip;

		// Token: 0x040027AB RID: 10155
		public FsmString style;
	}
}
