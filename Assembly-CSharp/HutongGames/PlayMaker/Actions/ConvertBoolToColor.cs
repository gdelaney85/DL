using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000650 RID: 1616
	[ActionCategory(ActionCategory.Convert)]
	[Tooltip("Converts a Bool value to a Color.")]
	public class ConvertBoolToColor : FsmStateAction
	{
		// Token: 0x06003516 RID: 13590 RVA: 0x000E7F74 File Offset: 0x000E6174
		public override void Reset()
		{
			this.boolVariable = null;
			this.colorVariable = null;
			this.falseColor = Color.black;
			this.trueColor = Color.white;
			this.everyFrame = false;
		}

		// Token: 0x06003517 RID: 13591 RVA: 0x000E7FAC File Offset: 0x000E61AC
		public override void OnEnter()
		{
			this.DoConvertBoolToColor();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003518 RID: 13592 RVA: 0x000E7FC8 File Offset: 0x000E61C8
		public override void OnUpdate()
		{
			this.DoConvertBoolToColor();
		}

		// Token: 0x06003519 RID: 13593 RVA: 0x000E7FD0 File Offset: 0x000E61D0
		private void DoConvertBoolToColor()
		{
			this.colorVariable.Value = ((!this.boolVariable.Value) ? this.falseColor.Value : this.trueColor.Value);
		}

		// Token: 0x04002620 RID: 9760
		[Tooltip("The Bool variable to test.")]
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmBool boolVariable;

		// Token: 0x04002621 RID: 9761
		[Tooltip("The Color variable to set based on the bool variable value.")]
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmColor colorVariable;

		// Token: 0x04002622 RID: 9762
		[Tooltip("Color if Bool variable is false.")]
		public FsmColor falseColor;

		// Token: 0x04002623 RID: 9763
		[Tooltip("Color if Bool variable is true.")]
		public FsmColor trueColor;

		// Token: 0x04002624 RID: 9764
		[Tooltip("Repeat every frame. Useful if the Bool variable is changing.")]
		public bool everyFrame;
	}
}
