using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200071E RID: 1822
	[Tooltip("Get the XYZ channels of a Vector3 Variable and store them in Float Variables.")]
	[ActionCategory(ActionCategory.Vector3)]
	public class GetVector3XYZ : FsmStateAction
	{
		// Token: 0x06003845 RID: 14405 RVA: 0x000F2188 File Offset: 0x000F0388
		public override void Reset()
		{
			this.vector3Variable = null;
			this.storeX = null;
			this.storeY = null;
			this.storeZ = null;
			this.everyFrame = false;
		}

		// Token: 0x06003846 RID: 14406 RVA: 0x000F21B0 File Offset: 0x000F03B0
		public override void OnEnter()
		{
			this.DoGetVector3XYZ();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003847 RID: 14407 RVA: 0x000F21CC File Offset: 0x000F03CC
		public override void OnUpdate()
		{
			this.DoGetVector3XYZ();
		}

		// Token: 0x06003848 RID: 14408 RVA: 0x000F21D4 File Offset: 0x000F03D4
		private void DoGetVector3XYZ()
		{
			if (this.vector3Variable == null)
			{
				return;
			}
			if (this.storeX != null)
			{
				this.storeX.Value = this.vector3Variable.Value.x;
			}
			if (this.storeY != null)
			{
				this.storeY.Value = this.vector3Variable.Value.y;
			}
			if (this.storeZ != null)
			{
				this.storeZ.Value = this.vector3Variable.Value.z;
			}
		}

		// Token: 0x04002986 RID: 10630
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmVector3 vector3Variable;

		// Token: 0x04002987 RID: 10631
		[UIHint(UIHint.Variable)]
		public FsmFloat storeX;

		// Token: 0x04002988 RID: 10632
		[UIHint(UIHint.Variable)]
		public FsmFloat storeY;

		// Token: 0x04002989 RID: 10633
		[UIHint(UIHint.Variable)]
		public FsmFloat storeZ;

		// Token: 0x0400298A RID: 10634
		public bool everyFrame;
	}
}
