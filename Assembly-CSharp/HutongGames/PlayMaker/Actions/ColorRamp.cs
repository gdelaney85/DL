using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000649 RID: 1609
	[Tooltip("Samples a Color on a continuous Colors gradient.")]
	[ActionCategory(ActionCategory.Color)]
	public class ColorRamp : FsmStateAction
	{
		// Token: 0x060034F1 RID: 13553 RVA: 0x000E7770 File Offset: 0x000E5970
		public override void Reset()
		{
			this.colors = new FsmColor[3];
			this.sampleAt = 0f;
			this.storeColor = null;
			this.everyFrame = false;
		}

		// Token: 0x060034F2 RID: 13554 RVA: 0x000E77A8 File Offset: 0x000E59A8
		public override void OnEnter()
		{
			this.DoColorRamp();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060034F3 RID: 13555 RVA: 0x000E77C4 File Offset: 0x000E59C4
		public override void OnUpdate()
		{
			this.DoColorRamp();
		}

		// Token: 0x060034F4 RID: 13556 RVA: 0x000E77CC File Offset: 0x000E59CC
		private void DoColorRamp()
		{
			if (this.colors == null)
			{
				return;
			}
			if (this.colors.Length == 0)
			{
				return;
			}
			if (this.sampleAt == null)
			{
				return;
			}
			if (this.storeColor == null)
			{
				return;
			}
			float num = Mathf.Clamp(this.sampleAt.Value, 0f, (float)(this.colors.Length - 1));
			Color value;
			if (num == 0f)
			{
				value = this.colors[0].Value;
			}
			else if (num == (float)this.colors.Length)
			{
				value = this.colors[this.colors.Length - 1].Value;
			}
			else
			{
				Color value2 = this.colors[Mathf.FloorToInt(num)].Value;
				Color value3 = this.colors[Mathf.CeilToInt(num)].Value;
				num -= Mathf.Floor(num);
				value = Color.Lerp(value2, value3, num);
			}
			this.storeColor.Value = value;
		}

		// Token: 0x060034F5 RID: 13557 RVA: 0x000E78BC File Offset: 0x000E5ABC
		public override string ErrorCheck()
		{
			if (this.colors.Length < 2)
			{
				return "Define at least 2 colors to make a gradient.";
			}
			return null;
		}

		// Token: 0x040025FC RID: 9724
		[RequiredField]
		[Tooltip("Array of colors to defining the gradient.")]
		public FsmColor[] colors;

		// Token: 0x040025FD RID: 9725
		[RequiredField]
		[Tooltip("Point on the gradient to sample. Should be between 0 and the number of colors in the gradient.")]
		public FsmFloat sampleAt;

		// Token: 0x040025FE RID: 9726
		[RequiredField]
		[Tooltip("Store the sampled color in a Color variable.")]
		[UIHint(UIHint.Variable)]
		public FsmColor storeColor;

		// Token: 0x040025FF RID: 9727
		[Tooltip("Repeat every frame while the state is active.")]
		public bool everyFrame;
	}
}
