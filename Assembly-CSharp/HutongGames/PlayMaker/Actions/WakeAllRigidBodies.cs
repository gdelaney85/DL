using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000884 RID: 2180
	[ActionCategory(ActionCategory.Physics)]
	[Tooltip("Rigid bodies start sleeping when they come to rest. This action wakes up all rigid bodies in the scene. E.g., if you Set Gravity and want objects at rest to respond.")]
	public class WakeAllRigidBodies : FsmStateAction
	{
		// Token: 0x06003E6E RID: 15982 RVA: 0x001084A0 File Offset: 0x001066A0
		public override void Reset()
		{
			this.everyFrame = false;
		}

		// Token: 0x06003E6F RID: 15983 RVA: 0x001084AC File Offset: 0x001066AC
		public override void OnEnter()
		{
			this.bodies = (UnityEngine.Object.FindObjectsOfType(typeof(Rigidbody)) as Rigidbody[]);
			this.DoWakeAll();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003E70 RID: 15984 RVA: 0x001084E0 File Offset: 0x001066E0
		public override void OnUpdate()
		{
			this.DoWakeAll();
		}

		// Token: 0x06003E71 RID: 15985 RVA: 0x001084E8 File Offset: 0x001066E8
		private void DoWakeAll()
		{
			this.bodies = (UnityEngine.Object.FindObjectsOfType(typeof(Rigidbody)) as Rigidbody[]);
			if (this.bodies != null)
			{
				foreach (Rigidbody rigidbody in this.bodies)
				{
					rigidbody.WakeUp();
				}
			}
		}

		// Token: 0x0400302D RID: 12333
		public bool everyFrame;

		// Token: 0x0400302E RID: 12334
		private Rigidbody[] bodies;
	}
}
