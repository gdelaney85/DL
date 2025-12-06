using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200085B RID: 2139
	[ActionCategory(ActionCategory.Trigonometry)]
	[Tooltip("Get the Tangent. You can use degrees, simply check on the DegToRad conversion")]
	public class GetTan : FsmStateAction
	{
		// Token: 0x06003DC7 RID: 15815 RVA: 0x001062A8 File Offset: 0x001044A8
		public override void Reset()
		{
			this.angle = null;
			this.DegToRad = true;
			this.everyFrame = false;
			this.result = null;
		}

		// Token: 0x06003DC8 RID: 15816 RVA: 0x001062CC File Offset: 0x001044CC
		public override void OnEnter()
		{
			this.DoTan();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003DC9 RID: 15817 RVA: 0x001062E8 File Offset: 0x001044E8
		public override void OnUpdate()
		{
			this.DoTan();
		}

		// Token: 0x06003DCA RID: 15818 RVA: 0x001062F0 File Offset: 0x001044F0
		private void DoTan()
		{
			float num = this.angle.Value;
			if (this.DegToRad.Value)
			{
				num *= 0.017453292f;
			}
			this.result.Value = Mathf.Tan(num);
		}

		// Token: 0x04002F83 RID: 12163
		[Tooltip("The angle. Note: You can use degrees, simply check DegtoRad if the angle is expressed in degrees.")]
		[RequiredField]
		public FsmFloat angle;

		// Token: 0x04002F84 RID: 12164
		[Tooltip("Check on if the angle is expressed in degrees.")]
		public FsmBool DegToRad;

		// Token: 0x04002F85 RID: 12165
		[Tooltip("The angle tan")]
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmFloat result;

		// Token: 0x04002F86 RID: 12166
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;
	}
}
