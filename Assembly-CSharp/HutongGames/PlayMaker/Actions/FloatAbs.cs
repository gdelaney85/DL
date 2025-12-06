using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000687 RID: 1671
	[Tooltip("Sets a Float variable to its absolute value.")]
	[ActionCategory(ActionCategory.Math)]
	public class FloatAbs : FsmStateAction
	{
		// Token: 0x060035E9 RID: 13801 RVA: 0x000EA744 File Offset: 0x000E8944
		public override void Reset()
		{
			this.floatVariable = null;
			this.everyFrame = false;
		}

		// Token: 0x060035EA RID: 13802 RVA: 0x000EA754 File Offset: 0x000E8954
		public override void OnEnter()
		{
			this.DoFloatAbs();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060035EB RID: 13803 RVA: 0x000EA770 File Offset: 0x000E8970
		public override void OnUpdate()
		{
			this.DoFloatAbs();
		}

		// Token: 0x060035EC RID: 13804 RVA: 0x000EA778 File Offset: 0x000E8978
		private void DoFloatAbs()
		{
			this.floatVariable.Value = Mathf.Abs(this.floatVariable.Value);
		}

		// Token: 0x040026E5 RID: 9957
		[RequiredField]
		[UIHint(UIHint.Variable)]
		[Tooltip("The Float variable.")]
		public FsmFloat floatVariable;

		// Token: 0x040026E6 RID: 9958
		[Tooltip("Repeat every frame. Useful if the Float variable is changing.")]
		public bool everyFrame;
	}
}
