using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200070F RID: 1807
	[ActionCategory(ActionCategory.Application)]
	[Tooltip("Gets the Width of the Screen in pixels.")]
	public class GetScreenWidth : FsmStateAction
	{
		// Token: 0x06003805 RID: 14341 RVA: 0x000F1704 File Offset: 0x000EF904
		public override void Reset()
		{
			this.storeScreenWidth = null;
		}

		// Token: 0x06003806 RID: 14342 RVA: 0x000F1710 File Offset: 0x000EF910
		public override void OnEnter()
		{
			this.storeScreenWidth.Value = (float)Screen.width;
			base.Finish();
		}

		// Token: 0x0400294A RID: 10570
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmFloat storeScreenWidth;
	}
}
