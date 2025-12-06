using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200065A RID: 1626
	[Tooltip("Converts a Material variable to an Object variable. Useful if you want to use Set Property (which only works on Object variables).")]
	[ActionCategory(ActionCategory.Convert)]
	public class ConvertMaterialToObject : FsmStateAction
	{
		// Token: 0x06003543 RID: 13635 RVA: 0x000E8564 File Offset: 0x000E6764
		public override void Reset()
		{
			this.materialVariable = null;
			this.objectVariable = null;
			this.everyFrame = false;
		}

		// Token: 0x06003544 RID: 13636 RVA: 0x000E857C File Offset: 0x000E677C
		public override void OnEnter()
		{
			this.DoConvertMaterialToObject();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003545 RID: 13637 RVA: 0x000E8598 File Offset: 0x000E6798
		public override void OnUpdate()
		{
			this.DoConvertMaterialToObject();
		}

		// Token: 0x06003546 RID: 13638 RVA: 0x000E85A0 File Offset: 0x000E67A0
		private void DoConvertMaterialToObject()
		{
			this.objectVariable.Value = this.materialVariable.Value;
		}

		// Token: 0x0400264A RID: 9802
		[UIHint(UIHint.Variable)]
		[Tooltip("The Material variable to convert to an Object.")]
		[RequiredField]
		public FsmMaterial materialVariable;

		// Token: 0x0400264B RID: 9803
		[UIHint(UIHint.Variable)]
		[Tooltip("Store the result in an Object variable.")]
		[RequiredField]
		public FsmObject objectVariable;

		// Token: 0x0400264C RID: 9804
		[Tooltip("Repeat every frame. Useful if the Material variable is changing.")]
		public bool everyFrame;
	}
}
