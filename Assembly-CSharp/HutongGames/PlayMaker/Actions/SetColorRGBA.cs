using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007E6 RID: 2022
	[ActionCategory(ActionCategory.Color)]
	[Tooltip("Sets the RGBA channels of a Color Variable. To leave any channel unchanged, set variable to 'None'.")]
	public class SetColorRGBA : FsmStateAction
	{
		// Token: 0x06003BC6 RID: 15302 RVA: 0x000FF38C File Offset: 0x000FD58C
		public override void Reset()
		{
			this.colorVariable = null;
			this.red = 0f;
			this.green = 0f;
			this.blue = 0f;
			this.alpha = 1f;
			this.everyFrame = false;
		}

		// Token: 0x06003BC7 RID: 15303 RVA: 0x000FF3E8 File Offset: 0x000FD5E8
		public override void OnEnter()
		{
			this.DoSetColorRGBA();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003BC8 RID: 15304 RVA: 0x000FF404 File Offset: 0x000FD604
		public override void OnUpdate()
		{
			this.DoSetColorRGBA();
		}

		// Token: 0x06003BC9 RID: 15305 RVA: 0x000FF40C File Offset: 0x000FD60C
		private void DoSetColorRGBA()
		{
			if (this.colorVariable == null)
			{
				return;
			}
			Color value = this.colorVariable.Value;
			if (!this.red.IsNone)
			{
				value.r = this.red.Value;
			}
			if (!this.green.IsNone)
			{
				value.g = this.green.Value;
			}
			if (!this.blue.IsNone)
			{
				value.b = this.blue.Value;
			}
			if (!this.alpha.IsNone)
			{
				value.a = this.alpha.Value;
			}
			this.colorVariable.Value = value;
		}

		// Token: 0x04002D5D RID: 11613
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmColor colorVariable;

		// Token: 0x04002D5E RID: 11614
		[HasFloatSlider(0f, 1f)]
		public FsmFloat red;

		// Token: 0x04002D5F RID: 11615
		[HasFloatSlider(0f, 1f)]
		public FsmFloat green;

		// Token: 0x04002D60 RID: 11616
		[HasFloatSlider(0f, 1f)]
		public FsmFloat blue;

		// Token: 0x04002D61 RID: 11617
		[HasFloatSlider(0f, 1f)]
		public FsmFloat alpha;

		// Token: 0x04002D62 RID: 11618
		public bool everyFrame;
	}
}
