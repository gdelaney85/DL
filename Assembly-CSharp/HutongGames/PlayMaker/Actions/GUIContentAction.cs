using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200069E RID: 1694
	[Tooltip("GUI base action - don't use!")]
	public abstract class GUIContentAction : GUIAction
	{
		// Token: 0x06003648 RID: 13896 RVA: 0x000EB8E0 File Offset: 0x000E9AE0
		public override void Reset()
		{
			base.Reset();
			this.image = null;
			this.text = string.Empty;
			this.tooltip = string.Empty;
			this.style = string.Empty;
		}

		// Token: 0x06003649 RID: 13897 RVA: 0x000EB920 File Offset: 0x000E9B20
		public override void OnGUI()
		{
			base.OnGUI();
			this.content = new GUIContent(this.text.Value, this.image.Value, this.tooltip.Value);
		}

		// Token: 0x0400274D RID: 10061
		public FsmTexture image;

		// Token: 0x0400274E RID: 10062
		public FsmString text;

		// Token: 0x0400274F RID: 10063
		public FsmString tooltip;

		// Token: 0x04002750 RID: 10064
		public FsmString style;

		// Token: 0x04002751 RID: 10065
		internal GUIContent content;
	}
}
