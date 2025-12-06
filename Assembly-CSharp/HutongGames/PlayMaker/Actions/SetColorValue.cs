using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007E7 RID: 2023
	[Tooltip("Sets the value of a Color Variable.")]
	[ActionCategory(ActionCategory.Color)]
	public class SetColorValue : FsmStateAction
	{
		// Token: 0x06003BCB RID: 15307 RVA: 0x000FF4D0 File Offset: 0x000FD6D0
		public override void Reset()
		{
			this.colorVariable = null;
			this.color = null;
			this.everyFrame = false;
		}

		// Token: 0x06003BCC RID: 15308 RVA: 0x000FF4E8 File Offset: 0x000FD6E8
		public override void OnEnter()
		{
			this.DoSetColorValue();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003BCD RID: 15309 RVA: 0x000FF504 File Offset: 0x000FD704
		public override void OnUpdate()
		{
			this.DoSetColorValue();
		}

		// Token: 0x06003BCE RID: 15310 RVA: 0x000FF50C File Offset: 0x000FD70C
		private void DoSetColorValue()
		{
			if (this.colorVariable != null)
			{
				this.colorVariable.Value = this.color.Value;
			}
		}

		// Token: 0x04002D63 RID: 11619
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmColor colorVariable;

		// Token: 0x04002D64 RID: 11620
		[RequiredField]
		public FsmColor color;

		// Token: 0x04002D65 RID: 11621
		public bool everyFrame;
	}
}
