using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200087C RID: 2172
	[ActionCategory(ActionCategory.Vector3)]
	[Tooltip("Multiplies a Vector3 variable by a Float.")]
	public class Vector3Multiply : FsmStateAction
	{
		// Token: 0x06003E52 RID: 15954 RVA: 0x00107E38 File Offset: 0x00106038
		public override void Reset()
		{
			this.vector3Variable = null;
			this.multiplyBy = 1f;
			this.everyFrame = false;
		}

		// Token: 0x06003E53 RID: 15955 RVA: 0x00107E58 File Offset: 0x00106058
		public override void OnEnter()
		{
			this.vector3Variable.Value = this.vector3Variable.Value * this.multiplyBy.Value;
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003E54 RID: 15956 RVA: 0x00107E9C File Offset: 0x0010609C
		public override void OnUpdate()
		{
			this.vector3Variable.Value = this.vector3Variable.Value * this.multiplyBy.Value;
		}

		// Token: 0x04003007 RID: 12295
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmVector3 vector3Variable;

		// Token: 0x04003008 RID: 12296
		[RequiredField]
		public FsmFloat multiplyBy;

		// Token: 0x04003009 RID: 12297
		public bool everyFrame;
	}
}
