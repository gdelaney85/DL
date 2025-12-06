using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200072F RID: 1839
	[Tooltip("Transforms position from world space to a Game Object's local space. The opposite of TransformPoint.")]
	[ActionCategory(ActionCategory.Transform)]
	public class InverseTransformPoint : FsmStateAction
	{
		// Token: 0x0600388E RID: 14478 RVA: 0x000F2D74 File Offset: 0x000F0F74
		public override void Reset()
		{
			this.gameObject = null;
			this.worldPosition = null;
			this.storeResult = null;
			this.everyFrame = false;
		}

		// Token: 0x0600388F RID: 14479 RVA: 0x000F2D94 File Offset: 0x000F0F94
		public override void OnEnter()
		{
			this.DoInverseTransformPoint();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003890 RID: 14480 RVA: 0x000F2DB0 File Offset: 0x000F0FB0
		public override void OnUpdate()
		{
			this.DoInverseTransformPoint();
		}

		// Token: 0x06003891 RID: 14481 RVA: 0x000F2DB8 File Offset: 0x000F0FB8
		private void DoInverseTransformPoint()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			this.storeResult.Value = ownerDefaultTarget.transform.InverseTransformPoint(this.worldPosition.Value);
		}

		// Token: 0x040029CB RID: 10699
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x040029CC RID: 10700
		[RequiredField]
		public FsmVector3 worldPosition;

		// Token: 0x040029CD RID: 10701
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmVector3 storeResult;

		// Token: 0x040029CE RID: 10702
		public bool everyFrame;
	}
}
