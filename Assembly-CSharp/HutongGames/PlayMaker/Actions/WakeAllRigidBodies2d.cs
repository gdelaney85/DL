using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000792 RID: 1938
	[ActionCategory(ActionCategory.Physics2D)]
	[Tooltip("Rigid bodies 2D start sleeping when they come to rest. This action wakes up all rigid bodies 2D in the scene. E.g., if you Set Gravity 2D and want objects at rest to respond.")]
	public class WakeAllRigidBodies2d : FsmStateAction
	{
		// Token: 0x06003A3B RID: 14907 RVA: 0x000FA244 File Offset: 0x000F8444
		public override void Reset()
		{
			this.everyFrame = false;
		}

		// Token: 0x06003A3C RID: 14908 RVA: 0x000FA250 File Offset: 0x000F8450
		public override void OnEnter()
		{
			this.DoWakeAll();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003A3D RID: 14909 RVA: 0x000FA26C File Offset: 0x000F846C
		public override void OnUpdate()
		{
			this.DoWakeAll();
		}

		// Token: 0x06003A3E RID: 14910 RVA: 0x000FA274 File Offset: 0x000F8474
		private void DoWakeAll()
		{
			Rigidbody2D[] array = UnityEngine.Object.FindObjectsOfType(typeof(Rigidbody2D)) as Rigidbody2D[];
			if (array != null)
			{
				foreach (Rigidbody2D rigidbody2D in array)
				{
					rigidbody2D.WakeUp();
				}
			}
		}

		// Token: 0x04002C04 RID: 11268
		[Tooltip("Repeat every frame. Note: This would be very expensive!")]
		public bool everyFrame;
	}
}
