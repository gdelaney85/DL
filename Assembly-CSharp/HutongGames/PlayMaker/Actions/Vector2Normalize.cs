using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200086E RID: 2158
	[ActionCategory(ActionCategory.Vector2)]
	[Tooltip("Normalizes a Vector2 Variable.")]
	public class Vector2Normalize : FsmStateAction
	{
		// Token: 0x06003E19 RID: 15897 RVA: 0x001070BC File Offset: 0x001052BC
		public override void Reset()
		{
			this.vector2Variable = null;
			this.everyFrame = false;
		}

		// Token: 0x06003E1A RID: 15898 RVA: 0x001070CC File Offset: 0x001052CC
		public override void OnEnter()
		{
			this.vector2Variable.Value = this.vector2Variable.Value.normalized;
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003E1B RID: 15899 RVA: 0x00107108 File Offset: 0x00105308
		public override void OnUpdate()
		{
			this.vector2Variable.Value = this.vector2Variable.Value.normalized;
		}

		// Token: 0x04002FC8 RID: 12232
		[Tooltip("The vector to normalize")]
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmVector2 vector2Variable;

		// Token: 0x04002FC9 RID: 12233
		[Tooltip("Repeat every frame")]
		public bool everyFrame;
	}
}
