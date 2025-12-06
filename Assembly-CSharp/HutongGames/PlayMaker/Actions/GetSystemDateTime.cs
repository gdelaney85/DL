using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000715 RID: 1813
	[Tooltip("Gets system date and time info and stores it in a string variable. An optional format string gives you a lot of control over the formatting (see online docs for format syntax).")]
	[ActionCategory(ActionCategory.Time)]
	public class GetSystemDateTime : FsmStateAction
	{
		// Token: 0x06003821 RID: 14369 RVA: 0x000F1A94 File Offset: 0x000EFC94
		public override void Reset()
		{
			this.storeString = null;
			this.format = "MM/dd/yyyy HH:mm";
		}

		// Token: 0x06003822 RID: 14370 RVA: 0x000F1AB0 File Offset: 0x000EFCB0
		public override void OnEnter()
		{
			this.storeString.Value = DateTime.Now.ToString(this.format.Value);
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003823 RID: 14371 RVA: 0x000F1AF4 File Offset: 0x000EFCF4
		public override void OnUpdate()
		{
			this.storeString.Value = DateTime.Now.ToString(this.format.Value);
		}

		// Token: 0x0400295E RID: 10590
		[Tooltip("Store System DateTime as a string.")]
		[UIHint(UIHint.Variable)]
		public FsmString storeString;

		// Token: 0x0400295F RID: 10591
		[Tooltip("Optional format string. E.g., MM/dd/yyyy HH:mm")]
		public FsmString format;

		// Token: 0x04002960 RID: 10592
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;
	}
}
