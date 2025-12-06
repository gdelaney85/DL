using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000711 RID: 1809
	[ActionCategory(ActionCategory.String)]
	[Tooltip("Gets the Left n characters from a String Variable.")]
	public class GetStringLeft : FsmStateAction
	{
		// Token: 0x0600380D RID: 14349 RVA: 0x000F17E8 File Offset: 0x000EF9E8
		public override void Reset()
		{
			this.stringVariable = null;
			this.charCount = 0;
			this.storeResult = null;
			this.everyFrame = false;
		}

		// Token: 0x0600380E RID: 14350 RVA: 0x000F180C File Offset: 0x000EFA0C
		public override void OnEnter()
		{
			this.DoGetStringLeft();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600380F RID: 14351 RVA: 0x000F1828 File Offset: 0x000EFA28
		public override void OnUpdate()
		{
			this.DoGetStringLeft();
		}

		// Token: 0x06003810 RID: 14352 RVA: 0x000F1830 File Offset: 0x000EFA30
		private void DoGetStringLeft()
		{
			if (this.stringVariable.IsNone)
			{
				return;
			}
			if (this.storeResult.IsNone)
			{
				return;
			}
			this.storeResult.Value = this.stringVariable.Value.Substring(0, Mathf.Clamp(this.charCount.Value, 0, this.stringVariable.Value.Length));
		}

		// Token: 0x0400294E RID: 10574
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmString stringVariable;

		// Token: 0x0400294F RID: 10575
		[Tooltip("Number of characters to get.")]
		public FsmInt charCount;

		// Token: 0x04002950 RID: 10576
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmString storeResult;

		// Token: 0x04002951 RID: 10577
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;
	}
}
