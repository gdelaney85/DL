using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000855 RID: 2133
	[Tooltip("Get the Arc Tangent 2 as in atan2(y,x). You can get the result in degrees, simply check on the RadToDeg conversion")]
	[ActionCategory(ActionCategory.Trigonometry)]
	public class GetAtan2 : FsmStateAction
	{
		// Token: 0x06003DAE RID: 15790 RVA: 0x00105ECC File Offset: 0x001040CC
		public override void Reset()
		{
			this.xValue = null;
			this.yValue = null;
			this.RadToDeg = true;
			this.everyFrame = false;
			this.angle = null;
		}

		// Token: 0x06003DAF RID: 15791 RVA: 0x00105F04 File Offset: 0x00104104
		public override void OnEnter()
		{
			this.DoATan();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003DB0 RID: 15792 RVA: 0x00105F20 File Offset: 0x00104120
		public override void OnUpdate()
		{
			this.DoATan();
		}

		// Token: 0x06003DB1 RID: 15793 RVA: 0x00105F28 File Offset: 0x00104128
		private void DoATan()
		{
			float num = Mathf.Atan2(this.yValue.Value, this.xValue.Value);
			if (this.RadToDeg.Value)
			{
				num *= 57.29578f;
			}
			this.angle.Value = num;
		}

		// Token: 0x04002F68 RID: 12136
		[Tooltip("The x value of the tan")]
		[RequiredField]
		public FsmFloat xValue;

		// Token: 0x04002F69 RID: 12137
		[Tooltip("The y value of the tan")]
		[RequiredField]
		public FsmFloat yValue;

		// Token: 0x04002F6A RID: 12138
		[UIHint(UIHint.Variable)]
		[Tooltip("The resulting angle. Note:If you want degrees, simply check RadToDeg")]
		[RequiredField]
		public FsmFloat angle;

		// Token: 0x04002F6B RID: 12139
		[Tooltip("Check on if you want the angle expressed in degrees.")]
		public FsmBool RadToDeg;

		// Token: 0x04002F6C RID: 12140
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;
	}
}
