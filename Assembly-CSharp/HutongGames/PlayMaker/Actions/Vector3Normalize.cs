using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200087D RID: 2173
	[ActionCategory(ActionCategory.Vector3)]
	[Tooltip("Normalizes a Vector3 Variable.")]
	public class Vector3Normalize : FsmStateAction
	{
		// Token: 0x06003E56 RID: 15958 RVA: 0x00107ED8 File Offset: 0x001060D8
		public override void Reset()
		{
			this.vector3Variable = null;
			this.everyFrame = false;
		}

		// Token: 0x06003E57 RID: 15959 RVA: 0x00107EE8 File Offset: 0x001060E8
		public override void OnEnter()
		{
			this.vector3Variable.Value = this.vector3Variable.Value.normalized;
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003E58 RID: 15960 RVA: 0x00107F24 File Offset: 0x00106124
		public override void OnUpdate()
		{
			this.vector3Variable.Value = this.vector3Variable.Value.normalized;
		}

		// Token: 0x0400300A RID: 12298
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmVector3 vector3Variable;

		// Token: 0x0400300B RID: 12299
		public bool everyFrame;
	}
}
