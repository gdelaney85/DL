using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200070D RID: 1805
	[ActionCategory(ActionCategory.Transform)]
	[Tooltip("Gets the Scale of a Game Object and stores it in a Vector3 Variable or each Axis in a Float Variable")]
	public class GetScale : FsmStateAction
	{
		// Token: 0x060037FD RID: 14333 RVA: 0x000F15DC File Offset: 0x000EF7DC
		public override void Reset()
		{
			this.gameObject = null;
			this.vector = null;
			this.xScale = null;
			this.yScale = null;
			this.zScale = null;
			this.space = Space.World;
			this.everyFrame = false;
		}

		// Token: 0x060037FE RID: 14334 RVA: 0x000F1610 File Offset: 0x000EF810
		public override void OnEnter()
		{
			this.DoGetScale();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060037FF RID: 14335 RVA: 0x000F162C File Offset: 0x000EF82C
		public override void OnUpdate()
		{
			this.DoGetScale();
		}

		// Token: 0x06003800 RID: 14336 RVA: 0x000F1634 File Offset: 0x000EF834
		private void DoGetScale()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			Vector3 value = (this.space != Space.World) ? ownerDefaultTarget.transform.localScale : ownerDefaultTarget.transform.lossyScale;
			this.vector.Value = value;
			this.xScale.Value = value.x;
			this.yScale.Value = value.y;
			this.zScale.Value = value.z;
		}

		// Token: 0x04002942 RID: 10562
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002943 RID: 10563
		[UIHint(UIHint.Variable)]
		public FsmVector3 vector;

		// Token: 0x04002944 RID: 10564
		[UIHint(UIHint.Variable)]
		public FsmFloat xScale;

		// Token: 0x04002945 RID: 10565
		[UIHint(UIHint.Variable)]
		public FsmFloat yScale;

		// Token: 0x04002946 RID: 10566
		[UIHint(UIHint.Variable)]
		public FsmFloat zScale;

		// Token: 0x04002947 RID: 10567
		public Space space;

		// Token: 0x04002948 RID: 10568
		public bool everyFrame;
	}
}
