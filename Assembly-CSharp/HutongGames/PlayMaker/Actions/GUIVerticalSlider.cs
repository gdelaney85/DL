using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006C2 RID: 1730
	[Tooltip("GUI Vertical Slider connected to a Float Variable.")]
	[ActionCategory(ActionCategory.GUI)]
	public class GUIVerticalSlider : GUIAction
	{
		// Token: 0x060036B9 RID: 14009 RVA: 0x000ED5FC File Offset: 0x000EB7FC
		public override void Reset()
		{
			base.Reset();
			this.floatVariable = null;
			this.topValue = 100f;
			this.bottomValue = 0f;
			this.sliderStyle = "verticalslider";
			this.thumbStyle = "verticalsliderthumb";
			this.width = 0.1f;
		}

		// Token: 0x060036BA RID: 14010 RVA: 0x000ED668 File Offset: 0x000EB868
		public override void OnGUI()
		{
			base.OnGUI();
			if (this.floatVariable != null)
			{
				this.floatVariable.Value = GUI.VerticalSlider(this.rect, this.floatVariable.Value, this.topValue.Value, this.bottomValue.Value, (!(this.sliderStyle.Value != string.Empty)) ? "verticalslider" : this.sliderStyle.Value, (!(this.thumbStyle.Value != string.Empty)) ? "verticalsliderthumb" : this.thumbStyle.Value);
			}
		}

		// Token: 0x040027D2 RID: 10194
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmFloat floatVariable;

		// Token: 0x040027D3 RID: 10195
		[RequiredField]
		public FsmFloat topValue;

		// Token: 0x040027D4 RID: 10196
		[RequiredField]
		public FsmFloat bottomValue;

		// Token: 0x040027D5 RID: 10197
		public FsmString sliderStyle;

		// Token: 0x040027D6 RID: 10198
		public FsmString thumbStyle;
	}
}
