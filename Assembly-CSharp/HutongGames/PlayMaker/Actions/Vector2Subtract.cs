using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000873 RID: 2163
	[ActionCategory(ActionCategory.Vector2)]
	[Tooltip("Subtracts a Vector2 value from a Vector2 variable.")]
	public class Vector2Subtract : FsmStateAction
	{
		// Token: 0x06003E2A RID: 15914 RVA: 0x00107518 File Offset: 0x00105718
		public override void Reset()
		{
			this.vector2Variable = null;
			this.subtractVector = new FsmVector2
			{
				UseVariable = true
			};
			this.everyFrame = false;
		}

		// Token: 0x06003E2B RID: 15915 RVA: 0x00107548 File Offset: 0x00105748
		public override void OnEnter()
		{
			this.vector2Variable.Value = this.vector2Variable.Value - this.subtractVector.Value;
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003E2C RID: 15916 RVA: 0x0010758C File Offset: 0x0010578C
		public override void OnUpdate()
		{
			this.vector2Variable.Value = this.vector2Variable.Value - this.subtractVector.Value;
		}

		// Token: 0x04002FE1 RID: 12257
		[RequiredField]
		[UIHint(UIHint.Variable)]
		[Tooltip("The Vector2 operand")]
		public FsmVector2 vector2Variable;

		// Token: 0x04002FE2 RID: 12258
		[RequiredField]
		[Tooltip("The vector2 to substract with")]
		public FsmVector2 subtractVector;

		// Token: 0x04002FE3 RID: 12259
		[Tooltip("Repeat every frame")]
		public bool everyFrame;
	}
}
