using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006DD RID: 1757
	[ActionCategory(ActionCategory.GameObject)]
	[Tooltip("Measures the Distance betweens 2 Game Objects and stores the result in a Float Variable.")]
	public class GetDistance : FsmStateAction
	{
		// Token: 0x06003726 RID: 14118 RVA: 0x000EEDF8 File Offset: 0x000ECFF8
		public override void Reset()
		{
			this.gameObject = null;
			this.target = null;
			this.storeResult = null;
			this.everyFrame = true;
		}

		// Token: 0x06003727 RID: 14119 RVA: 0x000EEE18 File Offset: 0x000ED018
		public override void OnEnter()
		{
			this.DoGetDistance();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003728 RID: 14120 RVA: 0x000EEE34 File Offset: 0x000ED034
		public override void OnUpdate()
		{
			this.DoGetDistance();
		}

		// Token: 0x06003729 RID: 14121 RVA: 0x000EEE3C File Offset: 0x000ED03C
		private void DoGetDistance()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null || this.target.Value == null || this.storeResult == null)
			{
				return;
			}
			this.storeResult.Value = Vector3.Distance(ownerDefaultTarget.transform.position, this.target.Value.transform.position);
		}

		// Token: 0x04002853 RID: 10323
		[Tooltip("Measure distance from this GameObject.")]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002854 RID: 10324
		[Tooltip("Target GameObject.")]
		[RequiredField]
		public FsmGameObject target;

		// Token: 0x04002855 RID: 10325
		[UIHint(UIHint.Variable)]
		[Tooltip("Store the distance in a float variable.")]
		[RequiredField]
		public FsmFloat storeResult;

		// Token: 0x04002856 RID: 10326
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;
	}
}
