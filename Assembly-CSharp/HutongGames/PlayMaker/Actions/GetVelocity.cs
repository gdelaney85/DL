using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000720 RID: 1824
	[ActionCategory(ActionCategory.Physics)]
	[Tooltip("Gets the Velocity of a Game Object and stores it in a Vector3 Variable or each Axis in a Float Variable. NOTE: The Game Object must have a Rigid Body.")]
	public class GetVelocity : ComponentAction<Rigidbody>
	{
		// Token: 0x0600384E RID: 14414 RVA: 0x000F22DC File Offset: 0x000F04DC
		public override void Reset()
		{
			this.gameObject = null;
			this.vector = null;
			this.x = null;
			this.y = null;
			this.z = null;
			this.space = Space.World;
			this.everyFrame = false;
		}

		// Token: 0x0600384F RID: 14415 RVA: 0x000F2310 File Offset: 0x000F0510
		public override void OnEnter()
		{
			this.DoGetVelocity();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003850 RID: 14416 RVA: 0x000F232C File Offset: 0x000F052C
		public override void OnUpdate()
		{
			this.DoGetVelocity();
		}

		// Token: 0x06003851 RID: 14417 RVA: 0x000F2334 File Offset: 0x000F0534
		private void DoGetVelocity()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (!base.UpdateCache(ownerDefaultTarget))
			{
				return;
			}
			Vector3 vector = base.rigidbody.velocity;
			if (this.space == Space.Self)
			{
				vector = ownerDefaultTarget.transform.InverseTransformDirection(vector);
			}
			this.vector.Value = vector;
			this.x.Value = vector.x;
			this.y.Value = vector.y;
			this.z.Value = vector.z;
		}

		// Token: 0x0400298D RID: 10637
		[RequiredField]
		[CheckForComponent(typeof(Rigidbody))]
		public FsmOwnerDefault gameObject;

		// Token: 0x0400298E RID: 10638
		[UIHint(UIHint.Variable)]
		public FsmVector3 vector;

		// Token: 0x0400298F RID: 10639
		[UIHint(UIHint.Variable)]
		public FsmFloat x;

		// Token: 0x04002990 RID: 10640
		[UIHint(UIHint.Variable)]
		public FsmFloat y;

		// Token: 0x04002991 RID: 10641
		[UIHint(UIHint.Variable)]
		public FsmFloat z;

		// Token: 0x04002992 RID: 10642
		public Space space;

		// Token: 0x04002993 RID: 10643
		public bool everyFrame;
	}
}
