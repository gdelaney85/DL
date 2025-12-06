using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200086D RID: 2157
	[ActionCategory(ActionCategory.Vector2)]
	[Tooltip("Multiplies a Vector2 variable by a Float.")]
	public class Vector2Multiply : FsmStateAction
	{
		// Token: 0x06003E15 RID: 15893 RVA: 0x0010701C File Offset: 0x0010521C
		public override void Reset()
		{
			this.vector2Variable = null;
			this.multiplyBy = 1f;
			this.everyFrame = false;
		}

		// Token: 0x06003E16 RID: 15894 RVA: 0x0010703C File Offset: 0x0010523C
		public override void OnEnter()
		{
			this.vector2Variable.Value = this.vector2Variable.Value * this.multiplyBy.Value;
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003E17 RID: 15895 RVA: 0x00107080 File Offset: 0x00105280
		public override void OnUpdate()
		{
			this.vector2Variable.Value = this.vector2Variable.Value * this.multiplyBy.Value;
		}

		// Token: 0x04002FC5 RID: 12229
		[Tooltip("The vector to Multiply")]
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmVector2 vector2Variable;

		// Token: 0x04002FC6 RID: 12230
		[RequiredField]
		[Tooltip("The multiplication factor")]
		public FsmFloat multiplyBy;

		// Token: 0x04002FC7 RID: 12231
		[Tooltip("Repeat every frame")]
		public bool everyFrame;
	}
}
