using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200068D RID: 1677
	[ActionCategory(ActionCategory.Math)]
	[Tooltip("Divides one Float by another.")]
	public class FloatDivide : FsmStateAction
	{
		// Token: 0x06003607 RID: 13831 RVA: 0x000EAB88 File Offset: 0x000E8D88
		public override void Reset()
		{
			this.floatVariable = null;
			this.divideBy = null;
			this.everyFrame = false;
		}

		// Token: 0x06003608 RID: 13832 RVA: 0x000EABA0 File Offset: 0x000E8DA0
		public override void OnEnter()
		{
			this.floatVariable.Value /= this.divideBy.Value;
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003609 RID: 13833 RVA: 0x000EABDC File Offset: 0x000E8DDC
		public override void OnUpdate()
		{
			this.floatVariable.Value /= this.divideBy.Value;
		}

		// Token: 0x040026FD RID: 9981
		[RequiredField]
		[Tooltip("The float variable to divide.")]
		[UIHint(UIHint.Variable)]
		public FsmFloat floatVariable;

		// Token: 0x040026FE RID: 9982
		[Tooltip("Divide the float variable by this value.")]
		[RequiredField]
		public FsmFloat divideBy;

		// Token: 0x040026FF RID: 9983
		[Tooltip("Repeate every frame. Useful if the variables are changing.")]
		public bool everyFrame;
	}
}
