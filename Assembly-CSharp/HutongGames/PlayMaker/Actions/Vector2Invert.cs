using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000869 RID: 2153
	[Tooltip("Reverses the direction of a Vector2 Variable. Same as multiplying by -1.")]
	[ActionCategory(ActionCategory.Vector2)]
	public class Vector2Invert : FsmStateAction
	{
		// Token: 0x06003E04 RID: 15876 RVA: 0x00106CF0 File Offset: 0x00104EF0
		public override void Reset()
		{
			this.vector2Variable = null;
			this.everyFrame = false;
		}

		// Token: 0x06003E05 RID: 15877 RVA: 0x00106D00 File Offset: 0x00104F00
		public override void OnEnter()
		{
			this.vector2Variable.Value = this.vector2Variable.Value * -1f;
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003E06 RID: 15878 RVA: 0x00106D34 File Offset: 0x00104F34
		public override void OnUpdate()
		{
			this.vector2Variable.Value = this.vector2Variable.Value * -1f;
		}

		// Token: 0x04002FB6 RID: 12214
		[Tooltip("The vector to invert")]
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmVector2 vector2Variable;

		// Token: 0x04002FB7 RID: 12215
		[Tooltip("Repeat every frame")]
		public bool everyFrame;
	}
}
