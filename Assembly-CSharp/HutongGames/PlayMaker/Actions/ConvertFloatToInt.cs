using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000655 RID: 1621
	[ActionCategory(ActionCategory.Convert)]
	[Tooltip("Converts a Float value to an Integer value.")]
	public class ConvertFloatToInt : FsmStateAction
	{
		// Token: 0x0600352F RID: 13615 RVA: 0x000E8294 File Offset: 0x000E6494
		public override void Reset()
		{
			this.floatVariable = null;
			this.intVariable = null;
			this.rounding = ConvertFloatToInt.FloatRounding.Nearest;
			this.everyFrame = false;
		}

		// Token: 0x06003530 RID: 13616 RVA: 0x000E82B4 File Offset: 0x000E64B4
		public override void OnEnter()
		{
			this.DoConvertFloatToInt();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003531 RID: 13617 RVA: 0x000E82D0 File Offset: 0x000E64D0
		public override void OnUpdate()
		{
			this.DoConvertFloatToInt();
		}

		// Token: 0x06003532 RID: 13618 RVA: 0x000E82D8 File Offset: 0x000E64D8
		private void DoConvertFloatToInt()
		{
			switch (this.rounding)
			{
			case ConvertFloatToInt.FloatRounding.RoundDown:
				this.intVariable.Value = Mathf.FloorToInt(this.floatVariable.Value);
				break;
			case ConvertFloatToInt.FloatRounding.RoundUp:
				this.intVariable.Value = Mathf.CeilToInt(this.floatVariable.Value);
				break;
			case ConvertFloatToInt.FloatRounding.Nearest:
				this.intVariable.Value = Mathf.RoundToInt(this.floatVariable.Value);
				break;
			}
		}

		// Token: 0x04002637 RID: 9783
		[RequiredField]
		[UIHint(UIHint.Variable)]
		[Tooltip("The Float variable to convert to an integer.")]
		public FsmFloat floatVariable;

		// Token: 0x04002638 RID: 9784
		[UIHint(UIHint.Variable)]
		[RequiredField]
		[Tooltip("Store the result in an Integer variable.")]
		public FsmInt intVariable;

		// Token: 0x04002639 RID: 9785
		public ConvertFloatToInt.FloatRounding rounding;

		// Token: 0x0400263A RID: 9786
		public bool everyFrame;

		// Token: 0x02000656 RID: 1622
		public enum FloatRounding
		{
			// Token: 0x0400263C RID: 9788
			RoundDown,
			// Token: 0x0400263D RID: 9789
			RoundUp,
			// Token: 0x0400263E RID: 9790
			Nearest
		}
	}
}
