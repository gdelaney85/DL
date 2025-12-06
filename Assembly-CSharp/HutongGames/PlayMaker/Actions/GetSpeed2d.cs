using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000778 RID: 1912
	[ActionCategory(ActionCategory.Physics2D)]
	[Tooltip("Gets the 2d Speed of a Game Object and stores it in a Float Variable. NOTE: The Game Object must have a rigid body 2D.")]
	public class GetSpeed2d : ComponentAction<Rigidbody2D>
	{
		// Token: 0x060039BD RID: 14781 RVA: 0x000F7C64 File Offset: 0x000F5E64
		public override void Reset()
		{
			this.gameObject = null;
			this.storeResult = null;
			this.everyFrame = false;
		}

		// Token: 0x060039BE RID: 14782 RVA: 0x000F7C7C File Offset: 0x000F5E7C
		public override void OnEnter()
		{
			this.DoGetSpeed();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060039BF RID: 14783 RVA: 0x000F7C98 File Offset: 0x000F5E98
		public override void OnUpdate()
		{
			this.DoGetSpeed();
		}

		// Token: 0x060039C0 RID: 14784 RVA: 0x000F7CA0 File Offset: 0x000F5EA0
		private void DoGetSpeed()
		{
			if (this.storeResult.IsNone)
			{
				return;
			}
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (!base.UpdateCache(ownerDefaultTarget))
			{
				return;
			}
			this.storeResult.Value = base.rigidbody2d.velocity.magnitude;
		}

		// Token: 0x04002B56 RID: 11094
		[CheckForComponent(typeof(Rigidbody2D))]
		[RequiredField]
		[Tooltip("The GameObject with the Rigidbody2D attached")]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002B57 RID: 11095
		[UIHint(UIHint.Variable)]
		[RequiredField]
		[Tooltip("The speed, or in technical terms: velocity magnitude")]
		public FsmFloat storeResult;

		// Token: 0x04002B58 RID: 11096
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;
	}
}
