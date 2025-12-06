using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006FF RID: 1791
	[Tooltip("Gets the Y Position of the mouse and stores it in a Float Variable.")]
	[ActionCategory(ActionCategory.Input)]
	public class GetMouseY : FsmStateAction
	{
		// Token: 0x060037C1 RID: 14273 RVA: 0x000F0BF0 File Offset: 0x000EEDF0
		public override void Reset()
		{
			this.storeResult = null;
			this.normalize = true;
		}

		// Token: 0x060037C2 RID: 14274 RVA: 0x000F0C00 File Offset: 0x000EEE00
		public override void OnEnter()
		{
			this.DoGetMouseY();
		}

		// Token: 0x060037C3 RID: 14275 RVA: 0x000F0C08 File Offset: 0x000EEE08
		public override void OnUpdate()
		{
			this.DoGetMouseY();
		}

		// Token: 0x060037C4 RID: 14276 RVA: 0x000F0C10 File Offset: 0x000EEE10
		private void DoGetMouseY()
		{
			if (this.storeResult != null)
			{
				float num = Input.mousePosition.y;
				if (this.normalize)
				{
					num /= (float)Screen.height;
				}
				this.storeResult.Value = num;
			}
		}

		// Token: 0x04002910 RID: 10512
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmFloat storeResult;

		// Token: 0x04002911 RID: 10513
		public bool normalize;
	}
}
