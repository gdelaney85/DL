using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000882 RID: 2178
	[ActionCategory(ActionCategory.Vector3)]
	[Tooltip("Subtracts a Vector3 value from a Vector3 variable.")]
	public class Vector3Subtract : FsmStateAction
	{
		// Token: 0x06003E66 RID: 15974 RVA: 0x001082FC File Offset: 0x001064FC
		public override void Reset()
		{
			this.vector3Variable = null;
			this.subtractVector = new FsmVector3
			{
				UseVariable = true
			};
			this.everyFrame = false;
		}

		// Token: 0x06003E67 RID: 15975 RVA: 0x0010832C File Offset: 0x0010652C
		public override void OnEnter()
		{
			this.vector3Variable.Value = this.vector3Variable.Value - this.subtractVector.Value;
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003E68 RID: 15976 RVA: 0x00108370 File Offset: 0x00106570
		public override void OnUpdate()
		{
			this.vector3Variable.Value = this.vector3Variable.Value - this.subtractVector.Value;
		}

		// Token: 0x04003025 RID: 12325
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmVector3 vector3Variable;

		// Token: 0x04003026 RID: 12326
		[RequiredField]
		public FsmVector3 subtractVector;

		// Token: 0x04003027 RID: 12327
		public bool everyFrame;
	}
}
