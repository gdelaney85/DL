using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000872 RID: 2162
	[ActionCategory(ActionCategory.Vector2)]
	[Tooltip("Rotates a Vector2 direction from Current towards Target.")]
	public class Vector2RotateTowards : FsmStateAction
	{
		// Token: 0x06003E26 RID: 15910 RVA: 0x001073A8 File Offset: 0x001055A8
		public override void Reset()
		{
			this.currentDirection = new FsmVector2
			{
				UseVariable = true
			};
			this.targetDirection = new FsmVector2
			{
				UseVariable = true
			};
			this.rotateSpeed = 360f;
		}

		// Token: 0x06003E27 RID: 15911 RVA: 0x001073F0 File Offset: 0x001055F0
		public override void OnEnter()
		{
			this.current = new Vector3(this.currentDirection.Value.x, this.currentDirection.Value.y, 0f);
			this.target = new Vector3(this.targetDirection.Value.x, this.targetDirection.Value.y, 0f);
		}

		// Token: 0x06003E28 RID: 15912 RVA: 0x0010746C File Offset: 0x0010566C
		public override void OnUpdate()
		{
			this.current.x = this.currentDirection.Value.x;
			this.current.y = this.currentDirection.Value.y;
			this.current = Vector3.RotateTowards(this.current, this.target, this.rotateSpeed.Value * 0.017453292f * Time.deltaTime, 1000f);
			this.currentDirection.Value = new Vector2(this.current.x, this.current.y);
		}

		// Token: 0x04002FDC RID: 12252
		[RequiredField]
		[Tooltip("The current direction. This will be the result of the rotation as well.")]
		public FsmVector2 currentDirection;

		// Token: 0x04002FDD RID: 12253
		[Tooltip("The direction to reach")]
		[RequiredField]
		public FsmVector2 targetDirection;

		// Token: 0x04002FDE RID: 12254
		[Tooltip("Rotation speed in degrees per second")]
		[RequiredField]
		public FsmFloat rotateSpeed;

		// Token: 0x04002FDF RID: 12255
		private Vector3 current;

		// Token: 0x04002FE0 RID: 12256
		private Vector3 target;
	}
}
