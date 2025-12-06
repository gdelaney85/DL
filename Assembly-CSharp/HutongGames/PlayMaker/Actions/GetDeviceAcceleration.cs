using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006DA RID: 1754
	[ActionCategory(ActionCategory.Device)]
	[Tooltip("Gets the last measured linear acceleration of a device and stores it in a Vector3 Variable.")]
	public class GetDeviceAcceleration : FsmStateAction
	{
		// Token: 0x0600371C RID: 14108 RVA: 0x000EEB88 File Offset: 0x000ECD88
		public override void Reset()
		{
			this.storeVector = null;
			this.storeX = null;
			this.storeY = null;
			this.storeZ = null;
			this.multiplier = 1f;
			this.everyFrame = false;
		}

		// Token: 0x0600371D RID: 14109 RVA: 0x000EEBC0 File Offset: 0x000ECDC0
		public override void OnEnter()
		{
			this.DoGetDeviceAcceleration();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600371E RID: 14110 RVA: 0x000EEBDC File Offset: 0x000ECDDC
		public override void OnUpdate()
		{
			this.DoGetDeviceAcceleration();
		}

		// Token: 0x0600371F RID: 14111 RVA: 0x000EEBE4 File Offset: 0x000ECDE4
		private void DoGetDeviceAcceleration()
		{
			Vector3 vector = new Vector3(Input.acceleration.x, Input.acceleration.y, Input.acceleration.z);
			if (!this.multiplier.IsNone)
			{
				vector *= this.multiplier.Value;
			}
			this.storeVector.Value = vector;
			this.storeX.Value = vector.x;
			this.storeY.Value = vector.y;
			this.storeZ.Value = vector.z;
		}

		// Token: 0x04002843 RID: 10307
		[UIHint(UIHint.Variable)]
		public FsmVector3 storeVector;

		// Token: 0x04002844 RID: 10308
		[UIHint(UIHint.Variable)]
		public FsmFloat storeX;

		// Token: 0x04002845 RID: 10309
		[UIHint(UIHint.Variable)]
		public FsmFloat storeY;

		// Token: 0x04002846 RID: 10310
		[UIHint(UIHint.Variable)]
		public FsmFloat storeZ;

		// Token: 0x04002847 RID: 10311
		public FsmFloat multiplier;

		// Token: 0x04002848 RID: 10312
		public bool everyFrame;
	}
}
