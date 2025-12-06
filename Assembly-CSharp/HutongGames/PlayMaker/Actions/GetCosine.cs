using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000859 RID: 2137
	[ActionCategory(ActionCategory.Trigonometry)]
	[Tooltip("Get the cosine. You can use degrees, simply check on the DegToRad conversion")]
	public class GetCosine : FsmStateAction
	{
		// Token: 0x06003DBD RID: 15805 RVA: 0x00106180 File Offset: 0x00104380
		public override void Reset()
		{
			this.angle = null;
			this.DegToRad = true;
			this.everyFrame = false;
			this.result = null;
		}

		// Token: 0x06003DBE RID: 15806 RVA: 0x001061A4 File Offset: 0x001043A4
		public override void OnEnter()
		{
			this.DoCosine();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003DBF RID: 15807 RVA: 0x001061C0 File Offset: 0x001043C0
		public override void OnUpdate()
		{
			this.DoCosine();
		}

		// Token: 0x06003DC0 RID: 15808 RVA: 0x001061C8 File Offset: 0x001043C8
		private void DoCosine()
		{
			float num = this.angle.Value;
			if (this.DegToRad.Value)
			{
				num *= 0.017453292f;
			}
			this.result.Value = Mathf.Cos(num);
		}

		// Token: 0x04002F7B RID: 12155
		[RequiredField]
		[Tooltip("The angle. Note: You can use degrees, simply check DegtoRad if the angle is expressed in degrees.")]
		public FsmFloat angle;

		// Token: 0x04002F7C RID: 12156
		[Tooltip("Check on if the angle is expressed in degrees.")]
		public FsmBool DegToRad;

		// Token: 0x04002F7D RID: 12157
		[RequiredField]
		[Tooltip("The angle cosinus")]
		[UIHint(UIHint.Variable)]
		public FsmFloat result;

		// Token: 0x04002F7E RID: 12158
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;
	}
}
