using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200072E RID: 1838
	[ActionCategory(ActionCategory.Transform)]
	[Tooltip("Transforms a Direction from world space to a Game Object's local space. The opposite of TransformDirection.")]
	public class InverseTransformDirection : FsmStateAction
	{
		// Token: 0x06003889 RID: 14473 RVA: 0x000F2CD8 File Offset: 0x000F0ED8
		public override void Reset()
		{
			this.gameObject = null;
			this.worldDirection = null;
			this.storeResult = null;
			this.everyFrame = false;
		}

		// Token: 0x0600388A RID: 14474 RVA: 0x000F2CF8 File Offset: 0x000F0EF8
		public override void OnEnter()
		{
			this.DoInverseTransformDirection();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600388B RID: 14475 RVA: 0x000F2D14 File Offset: 0x000F0F14
		public override void OnUpdate()
		{
			this.DoInverseTransformDirection();
		}

		// Token: 0x0600388C RID: 14476 RVA: 0x000F2D1C File Offset: 0x000F0F1C
		private void DoInverseTransformDirection()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			this.storeResult.Value = ownerDefaultTarget.transform.InverseTransformDirection(this.worldDirection.Value);
		}

		// Token: 0x040029C7 RID: 10695
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x040029C8 RID: 10696
		[RequiredField]
		public FsmVector3 worldDirection;

		// Token: 0x040029C9 RID: 10697
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmVector3 storeResult;

		// Token: 0x040029CA RID: 10698
		public bool everyFrame;
	}
}
