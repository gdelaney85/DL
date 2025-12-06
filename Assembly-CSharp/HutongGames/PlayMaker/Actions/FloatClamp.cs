using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200068B RID: 1675
	[ActionCategory(ActionCategory.Math)]
	[Tooltip("Clamps the value of Float Variable to a Min/Max range.")]
	public class FloatClamp : FsmStateAction
	{
		// Token: 0x060035FC RID: 13820 RVA: 0x000EA990 File Offset: 0x000E8B90
		public override void Reset()
		{
			this.floatVariable = null;
			this.minValue = null;
			this.maxValue = null;
			this.everyFrame = false;
		}

		// Token: 0x060035FD RID: 13821 RVA: 0x000EA9B0 File Offset: 0x000E8BB0
		public override void OnEnter()
		{
			this.DoClamp();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060035FE RID: 13822 RVA: 0x000EA9CC File Offset: 0x000E8BCC
		public override void OnUpdate()
		{
			this.DoClamp();
		}

		// Token: 0x060035FF RID: 13823 RVA: 0x000EA9D4 File Offset: 0x000E8BD4
		private void DoClamp()
		{
			this.floatVariable.Value = Mathf.Clamp(this.floatVariable.Value, this.minValue.Value, this.maxValue.Value);
		}

		// Token: 0x040026F2 RID: 9970
		[RequiredField]
		[Tooltip("Float variable to clamp.")]
		[UIHint(UIHint.Variable)]
		public FsmFloat floatVariable;

		// Token: 0x040026F3 RID: 9971
		[Tooltip("The minimum value.")]
		[RequiredField]
		public FsmFloat minValue;

		// Token: 0x040026F4 RID: 9972
		[Tooltip("The maximum value.")]
		[RequiredField]
		public FsmFloat maxValue;

		// Token: 0x040026F5 RID: 9973
		[Tooltip("Repeate every frame. Useful if the float variable is changing.")]
		public bool everyFrame;
	}
}
