using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000729 RID: 1833
	[ActionCategory(ActionCategory.Math)]
	[Tooltip("Clamp the value of an Integer Variable to a Min/Max range.")]
	public class IntClamp : FsmStateAction
	{
		// Token: 0x06003874 RID: 14452 RVA: 0x000F2920 File Offset: 0x000F0B20
		public override void Reset()
		{
			this.intVariable = null;
			this.minValue = null;
			this.maxValue = null;
			this.everyFrame = false;
		}

		// Token: 0x06003875 RID: 14453 RVA: 0x000F2940 File Offset: 0x000F0B40
		public override void OnEnter()
		{
			this.DoClamp();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003876 RID: 14454 RVA: 0x000F295C File Offset: 0x000F0B5C
		public override void OnUpdate()
		{
			this.DoClamp();
		}

		// Token: 0x06003877 RID: 14455 RVA: 0x000F2964 File Offset: 0x000F0B64
		private void DoClamp()
		{
			this.intVariable.Value = Mathf.Clamp(this.intVariable.Value, this.minValue.Value, this.maxValue.Value);
		}

		// Token: 0x040029AD RID: 10669
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmInt intVariable;

		// Token: 0x040029AE RID: 10670
		[RequiredField]
		public FsmInt minValue;

		// Token: 0x040029AF RID: 10671
		[RequiredField]
		public FsmInt maxValue;

		// Token: 0x040029B0 RID: 10672
		public bool everyFrame;
	}
}
