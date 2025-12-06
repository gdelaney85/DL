using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000879 RID: 2169
	[ActionCategory(ActionCategory.Vector3)]
	[Tooltip("Reverses the direction of a Vector3 Variable. Same as multiplying by -1.")]
	public class Vector3Invert : FsmStateAction
	{
		// Token: 0x06003E45 RID: 15941 RVA: 0x00107B7C File Offset: 0x00105D7C
		public override void Reset()
		{
			this.vector3Variable = null;
			this.everyFrame = false;
		}

		// Token: 0x06003E46 RID: 15942 RVA: 0x00107B8C File Offset: 0x00105D8C
		public override void OnEnter()
		{
			this.vector3Variable.Value = this.vector3Variable.Value * -1f;
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003E47 RID: 15943 RVA: 0x00107BC0 File Offset: 0x00105DC0
		public override void OnUpdate()
		{
			this.vector3Variable.Value = this.vector3Variable.Value * -1f;
		}

		// Token: 0x04002FFD RID: 12285
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmVector3 vector3Variable;

		// Token: 0x04002FFE RID: 12286
		public bool everyFrame;
	}
}
