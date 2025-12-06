using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200084F RID: 2127
	[ActionCategory(ActionCategory.Transform)]
	[Tooltip("Transforms a Position from a Game Object's local space to world space.")]
	public class TransformPoint : FsmStateAction
	{
		// Token: 0x06003D8A RID: 15754 RVA: 0x0010586C File Offset: 0x00103A6C
		public override void Reset()
		{
			this.gameObject = null;
			this.localPosition = null;
			this.storeResult = null;
			this.everyFrame = false;
		}

		// Token: 0x06003D8B RID: 15755 RVA: 0x0010588C File Offset: 0x00103A8C
		public override void OnEnter()
		{
			this.DoTransformPoint();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003D8C RID: 15756 RVA: 0x001058A8 File Offset: 0x00103AA8
		public override void OnUpdate()
		{
			this.DoTransformPoint();
		}

		// Token: 0x06003D8D RID: 15757 RVA: 0x001058B0 File Offset: 0x00103AB0
		private void DoTransformPoint()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			this.storeResult.Value = ownerDefaultTarget.transform.TransformPoint(this.localPosition.Value);
		}

		// Token: 0x04002F4A RID: 12106
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002F4B RID: 12107
		[RequiredField]
		public FsmVector3 localPosition;

		// Token: 0x04002F4C RID: 12108
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmVector3 storeResult;

		// Token: 0x04002F4D RID: 12109
		public bool everyFrame;
	}
}
