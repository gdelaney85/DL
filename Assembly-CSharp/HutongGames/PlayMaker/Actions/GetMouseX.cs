using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006FE RID: 1790
	[Tooltip("Gets the X Position of the mouse and stores it in a Float Variable.")]
	[ActionCategory(ActionCategory.Input)]
	public class GetMouseX : FsmStateAction
	{
		// Token: 0x060037BC RID: 14268 RVA: 0x000F0B80 File Offset: 0x000EED80
		public override void Reset()
		{
			this.storeResult = null;
			this.normalize = true;
		}

		// Token: 0x060037BD RID: 14269 RVA: 0x000F0B90 File Offset: 0x000EED90
		public override void OnEnter()
		{
			this.DoGetMouseX();
		}

		// Token: 0x060037BE RID: 14270 RVA: 0x000F0B98 File Offset: 0x000EED98
		public override void OnUpdate()
		{
			this.DoGetMouseX();
		}

		// Token: 0x060037BF RID: 14271 RVA: 0x000F0BA0 File Offset: 0x000EEDA0
		private void DoGetMouseX()
		{
			if (this.storeResult != null)
			{
				float num = Input.mousePosition.x;
				if (this.normalize)
				{
					num /= (float)Screen.width;
				}
				this.storeResult.Value = num;
			}
		}

		// Token: 0x0400290E RID: 10510
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmFloat storeResult;

		// Token: 0x0400290F RID: 10511
		public bool normalize;
	}
}
