using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000834 RID: 2100
	[ActionCategory(ActionCategory.Physics)]
	[Tooltip("Sets the Velocity of a Game Object. To leave any axis unchanged, set variable to 'None'. NOTE: Game object must have a rigidbody.")]
	public class SetVelocity : ComponentAction<Rigidbody>
	{
		// Token: 0x06003D1F RID: 15647 RVA: 0x00103684 File Offset: 0x00101884
		public override void Reset()
		{
			this.gameObject = null;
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
			this.space = Space.Self;
			this.everyFrame = false;
		}

		// Token: 0x06003D20 RID: 15648 RVA: 0x001036EC File Offset: 0x001018EC
		public override void OnPreprocess()
		{
			base.Fsm.HandleFixedUpdate = true;
		}

		// Token: 0x06003D21 RID: 15649 RVA: 0x001036FC File Offset: 0x001018FC
		public override void OnEnter()
		{
			this.DoSetVelocity();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003D22 RID: 15650 RVA: 0x00103718 File Offset: 0x00101918
		public override void OnFixedUpdate()
		{
			this.DoSetVelocity();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003D23 RID: 15651 RVA: 0x00103734 File Offset: 0x00101934
		private void DoSetVelocity()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (!base.UpdateCache(ownerDefaultTarget))
			{
				return;
			}
			Vector3 vector;
			if (this.vector.IsNone)
			{
				vector = ((this.space != Space.World) ? ownerDefaultTarget.transform.InverseTransformDirection(base.rigidbody.velocity) : base.rigidbody.velocity);
			}
			else
			{
				vector = this.vector.Value;
			}
			if (!this.x.IsNone)
			{
				vector.x = this.x.Value;
			}
			if (!this.y.IsNone)
			{
				vector.y = this.y.Value;
			}
			if (!this.z.IsNone)
			{
				vector.z = this.z.Value;
			}
			base.rigidbody.velocity = ((this.space != Space.World) ? ownerDefaultTarget.transform.TransformDirection(vector) : vector);
		}

		// Token: 0x04002EAE RID: 11950
		[CheckForComponent(typeof(Rigidbody))]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002EAF RID: 11951
		[UIHint(UIHint.Variable)]
		public FsmVector3 vector;

		// Token: 0x04002EB0 RID: 11952
		public FsmFloat x;

		// Token: 0x04002EB1 RID: 11953
		public FsmFloat y;

		// Token: 0x04002EB2 RID: 11954
		public FsmFloat z;

		// Token: 0x04002EB3 RID: 11955
		public Space space;

		// Token: 0x04002EB4 RID: 11956
		public bool everyFrame;
	}
}
