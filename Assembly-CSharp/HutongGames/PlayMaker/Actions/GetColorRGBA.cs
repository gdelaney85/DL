using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006D6 RID: 1750
	[Tooltip("Get the RGBA channels of a Color Variable and store them in Float Variables.")]
	[ActionCategory(ActionCategory.Color)]
	public class GetColorRGBA : FsmStateAction
	{
		// Token: 0x0600370A RID: 14090 RVA: 0x000EE788 File Offset: 0x000EC988
		public override void Reset()
		{
			this.color = null;
			this.storeRed = null;
			this.storeGreen = null;
			this.storeBlue = null;
			this.storeAlpha = null;
			this.everyFrame = false;
		}

		// Token: 0x0600370B RID: 14091 RVA: 0x000EE7C0 File Offset: 0x000EC9C0
		public override void OnEnter()
		{
			this.DoGetColorRGBA();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600370C RID: 14092 RVA: 0x000EE7DC File Offset: 0x000EC9DC
		public override void OnUpdate()
		{
			this.DoGetColorRGBA();
		}

		// Token: 0x0600370D RID: 14093 RVA: 0x000EE7E4 File Offset: 0x000EC9E4
		private void DoGetColorRGBA()
		{
			if (this.color.IsNone)
			{
				return;
			}
			this.storeRed.Value = this.color.Value.r;
			this.storeGreen.Value = this.color.Value.g;
			this.storeBlue.Value = this.color.Value.b;
			this.storeAlpha.Value = this.color.Value.a;
		}

		// Token: 0x0400282C RID: 10284
		[RequiredField]
		[UIHint(UIHint.Variable)]
		[Tooltip("The Color variable.")]
		public FsmColor color;

		// Token: 0x0400282D RID: 10285
		[Tooltip("Store the red channel in a float variable.")]
		[UIHint(UIHint.Variable)]
		public FsmFloat storeRed;

		// Token: 0x0400282E RID: 10286
		[UIHint(UIHint.Variable)]
		[Tooltip("Store the green channel in a float variable.")]
		public FsmFloat storeGreen;

		// Token: 0x0400282F RID: 10287
		[Tooltip("Store the blue channel in a float variable.")]
		[UIHint(UIHint.Variable)]
		public FsmFloat storeBlue;

		// Token: 0x04002830 RID: 10288
		[UIHint(UIHint.Variable)]
		[Tooltip("Store the alpha channel in a float variable.")]
		public FsmFloat storeAlpha;

		// Token: 0x04002831 RID: 10289
		[Tooltip("Repeat every frame. Useful if the color variable is changing.")]
		public bool everyFrame;
	}
}
