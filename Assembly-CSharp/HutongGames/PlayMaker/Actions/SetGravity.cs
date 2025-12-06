using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200080B RID: 2059
	[ActionCategory(ActionCategory.Physics)]
	[Tooltip("Sets the gravity vector, or individual axis.")]
	public class SetGravity : FsmStateAction
	{
		// Token: 0x06003C6B RID: 15467 RVA: 0x00101478 File Offset: 0x000FF678
		public override void Reset()
		{
			this.vector = null;
			this.x = new FsmFloat
			{
				UseVariable = true
			};
			this.y = new FsmFloat
			{
				UseVariable = true
			};
			this.z = new FsmFloat
			{
				UseVariable = true
			};
			this.everyFrame = false;
		}

		// Token: 0x06003C6C RID: 15468 RVA: 0x001014D0 File Offset: 0x000FF6D0
		public override void OnEnter()
		{
			this.DoSetGravity();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003C6D RID: 15469 RVA: 0x001014EC File Offset: 0x000FF6EC
		public override void OnUpdate()
		{
			this.DoSetGravity();
		}

		// Token: 0x06003C6E RID: 15470 RVA: 0x001014F4 File Offset: 0x000FF6F4
		private void DoSetGravity()
		{
			Vector3 value = this.vector.Value;
			if (!this.x.IsNone)
			{
				value.x = this.x.Value;
			}
			if (!this.y.IsNone)
			{
				value.y = this.y.Value;
			}
			if (!this.z.IsNone)
			{
				value.z = this.z.Value;
			}
			Physics.gravity = value;
		}

		// Token: 0x04002E19 RID: 11801
		public FsmVector3 vector;

		// Token: 0x04002E1A RID: 11802
		public FsmFloat x;

		// Token: 0x04002E1B RID: 11803
		public FsmFloat y;

		// Token: 0x04002E1C RID: 11804
		public FsmFloat z;

		// Token: 0x04002E1D RID: 11805
		public bool everyFrame;
	}
}
