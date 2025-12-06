using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000786 RID: 1926
	[ActionCategory(ActionCategory.Physics2D)]
	[Tooltip("Sets the gravity vector, or individual axis.")]
	public class SetGravity2d : FsmStateAction
	{
		// Token: 0x06003A02 RID: 14850 RVA: 0x000F9210 File Offset: 0x000F7410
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
			this.everyFrame = false;
		}

		// Token: 0x06003A03 RID: 14851 RVA: 0x000F9254 File Offset: 0x000F7454
		public override void OnEnter()
		{
			this.DoSetGravity();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003A04 RID: 14852 RVA: 0x000F9270 File Offset: 0x000F7470
		public override void OnUpdate()
		{
			this.DoSetGravity();
		}

		// Token: 0x06003A05 RID: 14853 RVA: 0x000F9278 File Offset: 0x000F7478
		private void DoSetGravity()
		{
			Vector2 value = this.vector.Value;
			if (!this.x.IsNone)
			{
				value.x = this.x.Value;
			}
			if (!this.y.IsNone)
			{
				value.y = this.y.Value;
			}
			Physics2D.gravity = value;
		}

		// Token: 0x04002BC3 RID: 11203
		[Tooltip("Gravity as Vector2.")]
		public FsmVector2 vector;

		// Token: 0x04002BC4 RID: 11204
		[Tooltip("Override the x value of the gravity")]
		public FsmFloat x;

		// Token: 0x04002BC5 RID: 11205
		[Tooltip("Override the y value of the gravity")]
		public FsmFloat y;

		// Token: 0x04002BC6 RID: 11206
		[Tooltip("Repeat every frame")]
		public bool everyFrame;
	}
}
