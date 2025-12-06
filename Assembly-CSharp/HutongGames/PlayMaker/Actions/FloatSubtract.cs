using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000693 RID: 1683
	[Tooltip("Subtracts a value from a Float Variable.")]
	[ActionCategory(ActionCategory.Math)]
	public class FloatSubtract : FsmStateAction
	{
		// Token: 0x0600361E RID: 13854 RVA: 0x000EAFF8 File Offset: 0x000E91F8
		public override void Reset()
		{
			this.floatVariable = null;
			this.subtract = null;
			this.everyFrame = false;
			this.perSecond = false;
		}

		// Token: 0x0600361F RID: 13855 RVA: 0x000EB018 File Offset: 0x000E9218
		public override void OnEnter()
		{
			this.DoFloatSubtract();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003620 RID: 13856 RVA: 0x000EB034 File Offset: 0x000E9234
		public override void OnUpdate()
		{
			this.DoFloatSubtract();
		}

		// Token: 0x06003621 RID: 13857 RVA: 0x000EB03C File Offset: 0x000E923C
		private void DoFloatSubtract()
		{
			if (!this.perSecond)
			{
				this.floatVariable.Value -= this.subtract.Value;
			}
			else
			{
				this.floatVariable.Value -= this.subtract.Value * Time.deltaTime;
			}
		}

		// Token: 0x0400271C RID: 10012
		[UIHint(UIHint.Variable)]
		[RequiredField]
		[Tooltip("The float variable to subtract from.")]
		public FsmFloat floatVariable;

		// Token: 0x0400271D RID: 10013
		[Tooltip("Value to subtract from the float variable.")]
		[RequiredField]
		public FsmFloat subtract;

		// Token: 0x0400271E RID: 10014
		[Tooltip("Repeat every frame while the state is active.")]
		public bool everyFrame;

		// Token: 0x0400271F RID: 10015
		[Tooltip("Used with Every Frame. Adds the value over one second to make the operation frame rate independent.")]
		public bool perSecond;
	}
}
