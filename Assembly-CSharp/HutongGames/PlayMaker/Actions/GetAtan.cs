using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000854 RID: 2132
	[Tooltip("Get the Arc Tangent. You can get the result in degrees, simply check on the RadToDeg conversion")]
	[ActionCategory(ActionCategory.Trigonometry)]
	public class GetAtan : FsmStateAction
	{
		// Token: 0x06003DA9 RID: 15785 RVA: 0x00105E38 File Offset: 0x00104038
		public override void Reset()
		{
			this.Value = null;
			this.RadToDeg = true;
			this.everyFrame = false;
			this.angle = null;
		}

		// Token: 0x06003DAA RID: 15786 RVA: 0x00105E5C File Offset: 0x0010405C
		public override void OnEnter()
		{
			this.DoATan();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003DAB RID: 15787 RVA: 0x00105E78 File Offset: 0x00104078
		public override void OnUpdate()
		{
			this.DoATan();
		}

		// Token: 0x06003DAC RID: 15788 RVA: 0x00105E80 File Offset: 0x00104080
		private void DoATan()
		{
			float num = Mathf.Atan(this.Value.Value);
			if (this.RadToDeg.Value)
			{
				num *= 57.29578f;
			}
			this.angle.Value = num;
		}

		// Token: 0x04002F64 RID: 12132
		[Tooltip("The value of the tan")]
		[RequiredField]
		public FsmFloat Value;

		// Token: 0x04002F65 RID: 12133
		[RequiredField]
		[Tooltip("The resulting angle. Note:If you want degrees, simply check RadToDeg")]
		[UIHint(UIHint.Variable)]
		public FsmFloat angle;

		// Token: 0x04002F66 RID: 12134
		[Tooltip("Check on if you want the angle expressed in degrees.")]
		public FsmBool RadToDeg;

		// Token: 0x04002F67 RID: 12135
		public bool everyFrame;
	}
}
