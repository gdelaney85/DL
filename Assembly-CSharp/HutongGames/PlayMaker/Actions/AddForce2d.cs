using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200076D RID: 1901
	[Tooltip("Adds a 2d force to a Game Object. Use Vector2 variable and/or Float variables for each axis.")]
	[ActionCategory(ActionCategory.Physics2D)]
	public class AddForce2d : ComponentAction<Rigidbody2D>
	{
		// Token: 0x06003983 RID: 14723 RVA: 0x000F63F0 File Offset: 0x000F45F0
		public override void Reset()
		{
			this.gameObject = null;
			this.atPosition = new FsmVector2
			{
				UseVariable = true
			};
			this.forceMode = ForceMode2D.Force;
			this.vector = null;
			this.vector3 = new FsmVector3
			{
				UseVariable = true
			};
			this.x = new FsmFloat
			{
				UseVariable = true
			};
			this.y = new FsmFloat
			{
				UseVariable = true
			};
			this.everyFrame = false;
		}

		// Token: 0x06003984 RID: 14724 RVA: 0x000F646C File Offset: 0x000F466C
		public override void OnPreprocess()
		{
			base.Fsm.HandleFixedUpdate = true;
		}

		// Token: 0x06003985 RID: 14725 RVA: 0x000F647C File Offset: 0x000F467C
		public override void OnEnter()
		{
			this.DoAddForce();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003986 RID: 14726 RVA: 0x000F6498 File Offset: 0x000F4698
		public override void OnFixedUpdate()
		{
			this.DoAddForce();
		}

		// Token: 0x06003987 RID: 14727 RVA: 0x000F64A0 File Offset: 0x000F46A0
		private void DoAddForce()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (!base.UpdateCache(ownerDefaultTarget))
			{
				return;
			}
			Vector2 force = (!this.vector.IsNone) ? this.vector.Value : new Vector2(this.x.Value, this.y.Value);
			if (!this.vector3.IsNone)
			{
				force.x = this.vector3.Value.x;
				force.y = this.vector3.Value.y;
			}
			if (!this.x.IsNone)
			{
				force.x = this.x.Value;
			}
			if (!this.y.IsNone)
			{
				force.y = this.y.Value;
			}
			if (!this.atPosition.IsNone)
			{
				base.rigidbody2d.AddForceAtPosition(force, this.atPosition.Value, this.forceMode);
			}
			else
			{
				base.rigidbody2d.AddForce(force, this.forceMode);
			}
		}

		// Token: 0x04002AE8 RID: 10984
		[CheckForComponent(typeof(Rigidbody2D))]
		[Tooltip("The GameObject to apply the force to.")]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002AE9 RID: 10985
		[Tooltip("Option for applying the force")]
		public ForceMode2D forceMode;

		// Token: 0x04002AEA RID: 10986
		[Tooltip("Optionally apply the force at a position on the object. This will also add some torque. The position is often returned from MousePick or GetCollision2dInfo actions.")]
		[UIHint(UIHint.Variable)]
		public FsmVector2 atPosition;

		// Token: 0x04002AEB RID: 10987
		[Tooltip("A Vector2 force to add. Optionally override any axis with the X, Y parameters.")]
		[UIHint(UIHint.Variable)]
		public FsmVector2 vector;

		// Token: 0x04002AEC RID: 10988
		[Tooltip("Force along the X axis. To leave unchanged, set to 'None'.")]
		public FsmFloat x;

		// Token: 0x04002AED RID: 10989
		[Tooltip("Force along the Y axis. To leave unchanged, set to 'None'.")]
		public FsmFloat y;

		// Token: 0x04002AEE RID: 10990
		[Tooltip("A Vector3 force to add. z is ignored")]
		public FsmVector3 vector3;

		// Token: 0x04002AEF RID: 10991
		[Tooltip("Repeat every frame while the state is active.")]
		public bool everyFrame;
	}
}
