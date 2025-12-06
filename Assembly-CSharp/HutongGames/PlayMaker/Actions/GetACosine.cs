using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000852 RID: 2130
	[ActionCategory(ActionCategory.Trigonometry)]
	[Tooltip("Get the Arc Cosine. You can get the result in degrees, simply check on the RadToDeg conversion")]
	public class GetACosine : FsmStateAction
	{
		// Token: 0x06003D9F RID: 15775 RVA: 0x00105D10 File Offset: 0x00103F10
		public override void Reset()
		{
			this.angle = null;
			this.RadToDeg = true;
			this.everyFrame = false;
			this.Value = null;
		}

		// Token: 0x06003DA0 RID: 15776 RVA: 0x00105D34 File Offset: 0x00103F34
		public override void OnEnter()
		{
			this.DoACosine();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003DA1 RID: 15777 RVA: 0x00105D50 File Offset: 0x00103F50
		public override void OnUpdate()
		{
			this.DoACosine();
		}

		// Token: 0x06003DA2 RID: 15778 RVA: 0x00105D58 File Offset: 0x00103F58
		private void DoACosine()
		{
			float num = Mathf.Acos(this.Value.Value);
			if (this.RadToDeg.Value)
			{
				num *= 57.29578f;
			}
			this.angle.Value = num;
		}

		// Token: 0x04002F5C RID: 12124
		[Tooltip("The value of the cosine")]
		[RequiredField]
		public FsmFloat Value;

		// Token: 0x04002F5D RID: 12125
		[Tooltip("The resulting angle. Note:If you want degrees, simply check RadToDeg")]
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmFloat angle;

		// Token: 0x04002F5E RID: 12126
		[Tooltip("Check on if you want the angle expressed in degrees.")]
		public FsmBool RadToDeg;

		// Token: 0x04002F5F RID: 12127
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;
	}
}
