using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006CC RID: 1740
	[ActionCategory(ActionCategory.Input)]
	[Tooltip("Gets the value of the specified Input Axis and stores it in a Float Variable. See Unity Input Manager docs.")]
	public class GetAxis : FsmStateAction
	{
		// Token: 0x060036E6 RID: 14054 RVA: 0x000EDEC4 File Offset: 0x000EC0C4
		public override void Reset()
		{
			this.axisName = string.Empty;
			this.multiplier = 1f;
			this.store = null;
			this.everyFrame = true;
		}

		// Token: 0x060036E7 RID: 14055 RVA: 0x000EDF00 File Offset: 0x000EC100
		public override void OnEnter()
		{
			this.DoGetAxis();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060036E8 RID: 14056 RVA: 0x000EDF1C File Offset: 0x000EC11C
		public override void OnUpdate()
		{
			this.DoGetAxis();
		}

		// Token: 0x060036E9 RID: 14057 RVA: 0x000EDF24 File Offset: 0x000EC124
		private void DoGetAxis()
		{
			if (FsmString.IsNullOrEmpty(this.axisName))
			{
				return;
			}
			float num = Input.GetAxis(this.axisName.Value);
			if (!this.multiplier.IsNone)
			{
				num *= this.multiplier.Value;
			}
			this.store.Value = num;
		}

		// Token: 0x04002805 RID: 10245
		[RequiredField]
		[Tooltip("The name of the axis. Set in the Unity Input Manager.")]
		public FsmString axisName;

		// Token: 0x04002806 RID: 10246
		[Tooltip("Axis values are in the range -1 to 1. Use the multiplier to set a larger range.")]
		public FsmFloat multiplier;

		// Token: 0x04002807 RID: 10247
		[UIHint(UIHint.Variable)]
		[Tooltip("Store the result in a float variable.")]
		[RequiredField]
		public FsmFloat store;

		// Token: 0x04002808 RID: 10248
		[Tooltip("Repeat every frame. Typically this would be set to True.")]
		public bool everyFrame;
	}
}
