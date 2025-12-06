using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000853 RID: 2131
	[ActionCategory(ActionCategory.Trigonometry)]
	[Tooltip("Get the Arc sine. You can get the result in degrees, simply check on the RadToDeg conversion")]
	public class GetASine : FsmStateAction
	{
		// Token: 0x06003DA4 RID: 15780 RVA: 0x00105DA4 File Offset: 0x00103FA4
		public override void Reset()
		{
			this.angle = null;
			this.RadToDeg = true;
			this.everyFrame = false;
			this.Value = null;
		}

		// Token: 0x06003DA5 RID: 15781 RVA: 0x00105DC8 File Offset: 0x00103FC8
		public override void OnEnter()
		{
			this.DoASine();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003DA6 RID: 15782 RVA: 0x00105DE4 File Offset: 0x00103FE4
		public override void OnUpdate()
		{
			this.DoASine();
		}

		// Token: 0x06003DA7 RID: 15783 RVA: 0x00105DEC File Offset: 0x00103FEC
		private void DoASine()
		{
			float num = Mathf.Asin(this.Value.Value);
			if (this.RadToDeg.Value)
			{
				num *= 57.29578f;
			}
			this.angle.Value = num;
		}

		// Token: 0x04002F60 RID: 12128
		[RequiredField]
		[Tooltip("The value of the sine")]
		public FsmFloat Value;

		// Token: 0x04002F61 RID: 12129
		[UIHint(UIHint.Variable)]
		[RequiredField]
		[Tooltip("The resulting angle. Note:If you want degrees, simply check RadToDeg")]
		public FsmFloat angle;

		// Token: 0x04002F62 RID: 12130
		[Tooltip("Check on if you want the angle expressed in degrees.")]
		public FsmBool RadToDeg;

		// Token: 0x04002F63 RID: 12131
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;
	}
}
