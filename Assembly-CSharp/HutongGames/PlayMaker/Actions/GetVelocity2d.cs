using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200077A RID: 1914
	[Tooltip("Gets the 2d Velocity of a Game Object and stores it in a Vector2 Variable or each Axis in a Float Variable. NOTE: The Game Object must have a Rigid Body 2D.")]
	[ActionCategory(ActionCategory.Physics2D)]
	public class GetVelocity2d : ComponentAction<Rigidbody2D>
	{
		// Token: 0x060039C6 RID: 14790 RVA: 0x000F7DD4 File Offset: 0x000F5FD4
		public override void Reset()
		{
			this.gameObject = null;
			this.vector = null;
			this.x = null;
			this.y = null;
			this.space = Space.World;
			this.everyFrame = false;
		}

		// Token: 0x060039C7 RID: 14791 RVA: 0x000F7E0C File Offset: 0x000F600C
		public override void OnEnter()
		{
			this.DoGetVelocity();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060039C8 RID: 14792 RVA: 0x000F7E28 File Offset: 0x000F6028
		public override void OnUpdate()
		{
			this.DoGetVelocity();
		}

		// Token: 0x060039C9 RID: 14793 RVA: 0x000F7E30 File Offset: 0x000F6030
		private void DoGetVelocity()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (!base.UpdateCache(ownerDefaultTarget))
			{
				return;
			}
			Vector2 vector = base.rigidbody2d.velocity;
			if (this.space == Space.Self)
			{
				vector = base.rigidbody2d.transform.InverseTransformDirection(vector);
			}
			this.vector.Value = vector;
			this.x.Value = vector.x;
			this.y.Value = vector.y;
		}

		// Token: 0x04002B5C RID: 11100
		[CheckForComponent(typeof(Rigidbody2D))]
		[RequiredField]
		[Tooltip("The GameObject with the Rigidbody2D attached")]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002B5D RID: 11101
		[UIHint(UIHint.Variable)]
		[Tooltip("The velocity")]
		public FsmVector2 vector;

		// Token: 0x04002B5E RID: 11102
		[UIHint(UIHint.Variable)]
		[Tooltip("The x value of the velocity")]
		public FsmFloat x;

		// Token: 0x04002B5F RID: 11103
		[Tooltip("The y value of the velocity")]
		[UIHint(UIHint.Variable)]
		public FsmFloat y;

		// Token: 0x04002B60 RID: 11104
		[Tooltip("The space reference to express the velocity")]
		public Space space;

		// Token: 0x04002B61 RID: 11105
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;
	}
}
