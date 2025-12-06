using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200085A RID: 2138
	[Tooltip("Get the sine. You can use degrees, simply check on the DegToRad conversion")]
	[ActionCategory(ActionCategory.Trigonometry)]
	public class GetSine : FsmStateAction
	{
		// Token: 0x06003DC2 RID: 15810 RVA: 0x00106214 File Offset: 0x00104414
		public override void Reset()
		{
			this.angle = null;
			this.DegToRad = true;
			this.everyFrame = false;
			this.result = null;
		}

		// Token: 0x06003DC3 RID: 15811 RVA: 0x00106238 File Offset: 0x00104438
		public override void OnEnter()
		{
			this.DoSine();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003DC4 RID: 15812 RVA: 0x00106254 File Offset: 0x00104454
		public override void OnUpdate()
		{
			this.DoSine();
		}

		// Token: 0x06003DC5 RID: 15813 RVA: 0x0010625C File Offset: 0x0010445C
		private void DoSine()
		{
			float num = this.angle.Value;
			if (this.DegToRad.Value)
			{
				num *= 0.017453292f;
			}
			this.result.Value = Mathf.Sin(num);
		}

		// Token: 0x04002F7F RID: 12159
		[Tooltip("The angle. Note: You can use degrees, simply check DegtoRad if the angle is expressed in degrees.")]
		[RequiredField]
		public FsmFloat angle;

		// Token: 0x04002F80 RID: 12160
		[Tooltip("Check on if the angle is expressed in degrees.")]
		public FsmBool DegToRad;

		// Token: 0x04002F81 RID: 12161
		[UIHint(UIHint.Variable)]
		[Tooltip("The angle tan")]
		[RequiredField]
		public FsmFloat result;

		// Token: 0x04002F82 RID: 12162
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;
	}
}
