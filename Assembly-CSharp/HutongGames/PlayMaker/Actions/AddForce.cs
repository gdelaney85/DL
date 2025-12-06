using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020005BA RID: 1466
	[ActionCategory(ActionCategory.Physics)]
	[Tooltip("Adds a force to a Game Object. Use Vector3 variable and/or Float variables for each axis.")]
	public class AddForce : ComponentAction<Rigidbody>
	{
		// Token: 0x06003261 RID: 12897 RVA: 0x000DA47C File Offset: 0x000D867C
		public override void Reset()
		{
			this.gameObject = null;
			this.atPosition = new FsmVector3
			{
				UseVariable = true
			};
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
			this.space = Space.World;
			this.forceMode = ForceMode.Force;
			this.everyFrame = false;
		}

		// Token: 0x06003262 RID: 12898 RVA: 0x000DA4FC File Offset: 0x000D86FC
		public override void OnPreprocess()
		{
			base.Fsm.HandleFixedUpdate = true;
		}

		// Token: 0x06003263 RID: 12899 RVA: 0x000DA50C File Offset: 0x000D870C
		public override void OnEnter()
		{
			this.DoAddForce();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003264 RID: 12900 RVA: 0x000DA528 File Offset: 0x000D8728
		public override void OnFixedUpdate()
		{
			this.DoAddForce();
		}

		// Token: 0x06003265 RID: 12901 RVA: 0x000DA530 File Offset: 0x000D8730
		private void DoAddForce()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (!base.UpdateCache(ownerDefaultTarget))
			{
				return;
			}
			Vector3 force = (!this.vector.IsNone) ? this.vector.Value : default(Vector3);
			if (!this.x.IsNone)
			{
				force.x = this.x.Value;
			}
			if (!this.y.IsNone)
			{
				force.y = this.y.Value;
			}
			if (!this.z.IsNone)
			{
				force.z = this.z.Value;
			}
			if (this.space == Space.World)
			{
				if (!this.atPosition.IsNone)
				{
					base.rigidbody.AddForceAtPosition(force, this.atPosition.Value, this.forceMode);
				}
				else
				{
					base.rigidbody.AddForce(force, this.forceMode);
				}
			}
			else
			{
				base.rigidbody.AddRelativeForce(force, this.forceMode);
			}
		}

		// Token: 0x040022CE RID: 8910
		[CheckForComponent(typeof(Rigidbody))]
		[RequiredField]
		[Tooltip("The GameObject to apply the force to.")]
		public FsmOwnerDefault gameObject;

		// Token: 0x040022CF RID: 8911
		[Tooltip("Optionally apply the force at a position on the object. This will also add some torque. The position is often returned from MousePick or GetCollisionInfo actions.")]
		[UIHint(UIHint.Variable)]
		public FsmVector3 atPosition;

		// Token: 0x040022D0 RID: 8912
		[UIHint(UIHint.Variable)]
		[Tooltip("A Vector3 force to add. Optionally override any axis with the X, Y, Z parameters.")]
		public FsmVector3 vector;

		// Token: 0x040022D1 RID: 8913
		[Tooltip("Force along the X axis. To leave unchanged, set to 'None'.")]
		public FsmFloat x;

		// Token: 0x040022D2 RID: 8914
		[Tooltip("Force along the Y axis. To leave unchanged, set to 'None'.")]
		public FsmFloat y;

		// Token: 0x040022D3 RID: 8915
		[Tooltip("Force along the Z axis. To leave unchanged, set to 'None'.")]
		public FsmFloat z;

		// Token: 0x040022D4 RID: 8916
		[Tooltip("Apply the force in world or local space.")]
		public Space space;

		// Token: 0x040022D5 RID: 8917
		[Tooltip("The type of force to apply. See Unity Physics docs.")]
		public ForceMode forceMode;

		// Token: 0x040022D6 RID: 8918
		[Tooltip("Repeat every frame while the state is active.")]
		public bool everyFrame;
	}
}
