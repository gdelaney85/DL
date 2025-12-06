using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200071A RID: 1818
	[ActionCategory(ActionCategory.Device)]
	[Tooltip("Gets the number of Touches.")]
	public class GetTouchCount : FsmStateAction
	{
		// Token: 0x06003832 RID: 14386 RVA: 0x000F1D74 File Offset: 0x000EFF74
		public override void Reset()
		{
			this.storeCount = null;
			this.everyFrame = false;
		}

		// Token: 0x06003833 RID: 14387 RVA: 0x000F1D84 File Offset: 0x000EFF84
		public override void OnEnter()
		{
			this.DoGetTouchCount();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003834 RID: 14388 RVA: 0x000F1DA0 File Offset: 0x000EFFA0
		public override void OnUpdate()
		{
			this.DoGetTouchCount();
		}

		// Token: 0x06003835 RID: 14389 RVA: 0x000F1DA8 File Offset: 0x000EFFA8
		private void DoGetTouchCount()
		{
			this.storeCount.Value = Input.touchCount;
		}

		// Token: 0x04002972 RID: 10610
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmInt storeCount;

		// Token: 0x04002973 RID: 10611
		public bool everyFrame;
	}
}
