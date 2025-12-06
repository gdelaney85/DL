using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006A0 RID: 1696
	[Tooltip("GUI Horizontal Slider connected to a Float Variable.")]
	[ActionCategory(ActionCategory.GUI)]
	public class GUIHorizontalSlider : GUIAction
	{
		// Token: 0x06003650 RID: 13904 RVA: 0x000EBB78 File Offset: 0x000E9D78
		public override void Reset()
		{
			base.Reset();
			this.floatVariable = null;
			this.leftValue = 0f;
			this.rightValue = 100f;
			this.sliderStyle = "horizontalslider";
			this.thumbStyle = "horizontalsliderthumb";
		}

		// Token: 0x06003651 RID: 13905 RVA: 0x000EBBD4 File Offset: 0x000E9DD4
		public override void OnGUI()
		{
			base.OnGUI();
			if (this.floatVariable != null)
			{
				this.floatVariable.Value = GUI.HorizontalSlider(this.rect, this.floatVariable.Value, this.leftValue.Value, this.rightValue.Value, (!(this.sliderStyle.Value != string.Empty)) ? "horizontalslider" : this.sliderStyle.Value, (!(this.thumbStyle.Value != string.Empty)) ? "horizontalsliderthumb" : this.thumbStyle.Value);
			}
		}

		// Token: 0x0400275D RID: 10077
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmFloat floatVariable;

		// Token: 0x0400275E RID: 10078
		[RequiredField]
		public FsmFloat leftValue;

		// Token: 0x0400275F RID: 10079
		[RequiredField]
		public FsmFloat rightValue;

		// Token: 0x04002760 RID: 10080
		public FsmString sliderStyle;

		// Token: 0x04002761 RID: 10081
		public FsmString thumbStyle;
	}
}
