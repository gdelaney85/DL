using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006A3 RID: 1699
	[Tooltip("Begin a GUILayout block of GUI controls in a fixed screen area. NOTE: Block must end with a corresponding GUILayoutEndArea.")]
	[ActionCategory(ActionCategory.GUILayout)]
	public class GUILayoutBeginArea : FsmStateAction
	{
		// Token: 0x06003658 RID: 13912 RVA: 0x000EBD7C File Offset: 0x000E9F7C
		public override void Reset()
		{
			this.screenRect = null;
			this.left = 0f;
			this.top = 0f;
			this.width = 1f;
			this.height = 1f;
			this.normalized = true;
			this.style = string.Empty;
		}

		// Token: 0x06003659 RID: 13913 RVA: 0x000EBDEC File Offset: 0x000E9FEC
		public override void OnGUI()
		{
			this.rect = (this.screenRect.IsNone ? default(Rect) : this.screenRect.Value);
			if (!this.left.IsNone)
			{
				this.rect.x = this.left.Value;
			}
			if (!this.top.IsNone)
			{
				this.rect.y = this.top.Value;
			}
			if (!this.width.IsNone)
			{
				this.rect.width = this.width.Value;
			}
			if (!this.height.IsNone)
			{
				this.rect.height = this.height.Value;
			}
			if (this.normalized.Value)
			{
				this.rect.x = this.rect.x * (float)Screen.width;
				this.rect.width = this.rect.width * (float)Screen.width;
				this.rect.y = this.rect.y * (float)Screen.height;
				this.rect.height = this.rect.height * (float)Screen.height;
			}
			GUILayout.BeginArea(this.rect, GUIContent.none, this.style.Value);
		}

		// Token: 0x04002764 RID: 10084
		[UIHint(UIHint.Variable)]
		public FsmRect screenRect;

		// Token: 0x04002765 RID: 10085
		public FsmFloat left;

		// Token: 0x04002766 RID: 10086
		public FsmFloat top;

		// Token: 0x04002767 RID: 10087
		public FsmFloat width;

		// Token: 0x04002768 RID: 10088
		public FsmFloat height;

		// Token: 0x04002769 RID: 10089
		public FsmBool normalized;

		// Token: 0x0400276A RID: 10090
		public FsmString style;

		// Token: 0x0400276B RID: 10091
		private Rect rect;
	}
}
