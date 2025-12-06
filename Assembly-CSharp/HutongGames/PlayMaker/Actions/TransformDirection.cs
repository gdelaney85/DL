using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200084C RID: 2124
	[Tooltip("Transforms a Direction from a Game Object's local space to world space.")]
	[ActionCategory(ActionCategory.Transform)]
	public class TransformDirection : FsmStateAction
	{
		// Token: 0x06003D82 RID: 15746 RVA: 0x001055C0 File Offset: 0x001037C0
		public override void Reset()
		{
			this.gameObject = null;
			this.localDirection = null;
			this.storeResult = null;
			this.everyFrame = false;
		}

		// Token: 0x06003D83 RID: 15747 RVA: 0x001055E0 File Offset: 0x001037E0
		public override void OnEnter()
		{
			this.DoTransformDirection();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003D84 RID: 15748 RVA: 0x001055FC File Offset: 0x001037FC
		public override void OnUpdate()
		{
			this.DoTransformDirection();
		}

		// Token: 0x06003D85 RID: 15749 RVA: 0x00105604 File Offset: 0x00103804
		private void DoTransformDirection()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			this.storeResult.Value = ownerDefaultTarget.transform.TransformDirection(this.localDirection.Value);
		}

		// Token: 0x04002F3B RID: 12091
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002F3C RID: 12092
		[RequiredField]
		public FsmVector3 localDirection;

		// Token: 0x04002F3D RID: 12093
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmVector3 storeResult;

		// Token: 0x04002F3E RID: 12094
		public bool everyFrame;
	}
}
