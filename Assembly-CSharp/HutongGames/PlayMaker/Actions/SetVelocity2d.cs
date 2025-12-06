using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200078C RID: 1932
	[ActionCategory(ActionCategory.Physics2D)]
	[Tooltip("Sets the 2d Velocity of a Game Object. To leave any axis unchanged, set variable to 'None'. NOTE: Game object must have a rigidbody 2D.")]
	public class SetVelocity2d : ComponentAction<Rigidbody2D>
	{
		// Token: 0x06003A1C RID: 14876 RVA: 0x000F9724 File Offset: 0x000F7924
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
			this.everyFrame = false;
		}

		// Token: 0x06003A1D RID: 14877 RVA: 0x000F9770 File Offset: 0x000F7970
		public override void Awake()
		{
			base.Fsm.HandleFixedUpdate = true;
		}

		// Token: 0x06003A1E RID: 14878 RVA: 0x000F9780 File Offset: 0x000F7980
		public override void OnEnter()
		{
			this.DoSetVelocity();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003A1F RID: 14879 RVA: 0x000F979C File Offset: 0x000F799C
		public override void OnFixedUpdate()
		{
			this.DoSetVelocity();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003A20 RID: 14880 RVA: 0x000F97B8 File Offset: 0x000F79B8
		private void DoSetVelocity()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (!base.UpdateCache(ownerDefaultTarget))
			{
				return;
			}
			Vector2 velocity;
			if (this.vector.IsNone)
			{
				velocity = base.rigidbody2d.velocity;
			}
			else
			{
				velocity = this.vector.Value;
			}
			if (!this.x.IsNone)
			{
				velocity.x = this.x.Value;
			}
			if (!this.y.IsNone)
			{
				velocity.y = this.y.Value;
			}
			base.rigidbody2d.velocity = velocity;
		}

		// Token: 0x04002BDA RID: 11226
		[RequiredField]
		[CheckForComponent(typeof(Rigidbody2D))]
		[Tooltip("The GameObject with the Rigidbody2D attached")]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002BDB RID: 11227
		[Tooltip("A Vector2 value for the velocity")]
		public FsmVector2 vector;

		// Token: 0x04002BDC RID: 11228
		[Tooltip("The y value of the velocity. Overrides 'Vector' x value if set")]
		public FsmFloat x;

		// Token: 0x04002BDD RID: 11229
		[Tooltip("The y value of the velocity. Overrides 'Vector' y value if set")]
		public FsmFloat y;

		// Token: 0x04002BDE RID: 11230
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;
	}
}
