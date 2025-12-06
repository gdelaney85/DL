using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000657 RID: 1623
	[ActionCategory(ActionCategory.Convert)]
	[Tooltip("Converts a Float value to a String value with optional format.")]
	public class ConvertFloatToString : FsmStateAction
	{
		// Token: 0x06003534 RID: 13620 RVA: 0x000E836C File Offset: 0x000E656C
		public override void Reset()
		{
			this.floatVariable = null;
			this.stringVariable = null;
			this.everyFrame = false;
			this.format = null;
		}

		// Token: 0x06003535 RID: 13621 RVA: 0x000E838C File Offset: 0x000E658C
		public override void OnEnter()
		{
			this.DoConvertFloatToString();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003536 RID: 13622 RVA: 0x000E83A8 File Offset: 0x000E65A8
		public override void OnUpdate()
		{
			this.DoConvertFloatToString();
		}

		// Token: 0x06003537 RID: 13623 RVA: 0x000E83B0 File Offset: 0x000E65B0
		private void DoConvertFloatToString()
		{
			if (this.format.IsNone || string.IsNullOrEmpty(this.format.Value))
			{
				this.stringVariable.Value = this.floatVariable.Value.ToString();
			}
			else
			{
				this.stringVariable.Value = this.floatVariable.Value.ToString(this.format.Value);
			}
		}

		// Token: 0x0400263F RID: 9791
		[RequiredField]
		[UIHint(UIHint.Variable)]
		[Tooltip("The float variable to convert.")]
		public FsmFloat floatVariable;

		// Token: 0x04002640 RID: 9792
		[UIHint(UIHint.Variable)]
		[RequiredField]
		[Tooltip("A string variable to store the converted value.")]
		public FsmString stringVariable;

		// Token: 0x04002641 RID: 9793
		[Tooltip("Optional Format, allows for leading zeroes. E.g., 0000")]
		public FsmString format;

		// Token: 0x04002642 RID: 9794
		[Tooltip("Repeat every frame. Useful if the float variable is changing.")]
		public bool everyFrame;
	}
}
