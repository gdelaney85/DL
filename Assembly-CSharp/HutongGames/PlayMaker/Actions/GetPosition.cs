using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000704 RID: 1796
	[ActionCategory(ActionCategory.Transform)]
	[Tooltip("Gets the Position of a Game Object and stores it in a Vector3 Variable or each Axis in a Float Variable")]
	public class GetPosition : FsmStateAction
	{
		// Token: 0x060037D5 RID: 14293 RVA: 0x000F0EF4 File Offset: 0x000EF0F4
		public override void Reset()
		{
			this.gameObject = null;
			this.vector = null;
			this.x = null;
			this.y = null;
			this.z = null;
			this.space = Space.World;
			this.everyFrame = false;
		}

		// Token: 0x060037D6 RID: 14294 RVA: 0x000F0F28 File Offset: 0x000EF128
		public override void OnEnter()
		{
			this.DoGetPosition();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060037D7 RID: 14295 RVA: 0x000F0F44 File Offset: 0x000EF144
		public override void OnUpdate()
		{
			this.DoGetPosition();
		}

		// Token: 0x060037D8 RID: 14296 RVA: 0x000F0F4C File Offset: 0x000EF14C
		private void DoGetPosition()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			Vector3 value = (this.space != Space.World) ? ownerDefaultTarget.transform.localPosition : ownerDefaultTarget.transform.position;
			this.vector.Value = value;
			this.x.Value = value.x;
			this.y.Value = value.y;
			this.z.Value = value.z;
		}

		// Token: 0x0400291E RID: 10526
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x0400291F RID: 10527
		[UIHint(UIHint.Variable)]
		public FsmVector3 vector;

		// Token: 0x04002920 RID: 10528
		[UIHint(UIHint.Variable)]
		public FsmFloat x;

		// Token: 0x04002921 RID: 10529
		[UIHint(UIHint.Variable)]
		public FsmFloat y;

		// Token: 0x04002922 RID: 10530
		[UIHint(UIHint.Variable)]
		public FsmFloat z;

		// Token: 0x04002923 RID: 10531
		public Space space;

		// Token: 0x04002924 RID: 10532
		public bool everyFrame;
	}
}
