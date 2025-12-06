using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200070E RID: 1806
	[ActionCategory(ActionCategory.Application)]
	[Tooltip("Gets the Height of the Screen in pixels.")]
	public class GetScreenHeight : FsmStateAction
	{
		// Token: 0x06003802 RID: 14338 RVA: 0x000F16D4 File Offset: 0x000EF8D4
		public override void Reset()
		{
			this.storeScreenHeight = null;
		}

		// Token: 0x06003803 RID: 14339 RVA: 0x000F16E0 File Offset: 0x000EF8E0
		public override void OnEnter()
		{
			this.storeScreenHeight.Value = (float)Screen.height;
			base.Finish();
		}

		// Token: 0x04002949 RID: 10569
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmFloat storeScreenHeight;
	}
}
