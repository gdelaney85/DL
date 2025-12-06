using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200069B RID: 1691
	[Tooltip("GUI base action - don't use!")]
	public abstract class GUIAction : FsmStateAction
	{
		// Token: 0x06003640 RID: 13888 RVA: 0x000EB628 File Offset: 0x000E9828
		public override void Reset()
		{
			this.screenRect = null;
			this.left = 0f;
			this.top = 0f;
			this.width = 1f;
			this.height = 1f;
			this.normalized = true;
		}

		// Token: 0x06003641 RID: 13889 RVA: 0x000EB688 File Offset: 0x000E9888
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
		}

		// Token: 0x04002744 RID: 10052
		[UIHint(UIHint.Variable)]
		public FsmRect screenRect;

		// Token: 0x04002745 RID: 10053
		public FsmFloat left;

		// Token: 0x04002746 RID: 10054
		public FsmFloat top;

		// Token: 0x04002747 RID: 10055
		public FsmFloat width;

		// Token: 0x04002748 RID: 10056
		public FsmFloat height;

		// Token: 0x04002749 RID: 10057
		[RequiredField]
		public FsmBool normalized;

		// Token: 0x0400274A RID: 10058
		internal Rect rect;
	}
}
