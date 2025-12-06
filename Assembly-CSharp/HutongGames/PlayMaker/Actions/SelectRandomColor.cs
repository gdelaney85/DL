using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007CE RID: 1998
	[Tooltip("Select a random Color from an array of Colors.")]
	[ActionCategory(ActionCategory.Color)]
	public class SelectRandomColor : FsmStateAction
	{
		// Token: 0x06003B63 RID: 15203 RVA: 0x000FDF14 File Offset: 0x000FC114
		public override void Reset()
		{
			this.colors = new FsmColor[3];
			this.weights = new FsmFloat[]
			{
				1f,
				1f,
				1f
			};
			this.storeColor = null;
		}

		// Token: 0x06003B64 RID: 15204 RVA: 0x000FDF68 File Offset: 0x000FC168
		public override void OnEnter()
		{
			this.DoSelectRandomColor();
			base.Finish();
		}

		// Token: 0x06003B65 RID: 15205 RVA: 0x000FDF78 File Offset: 0x000FC178
		private void DoSelectRandomColor()
		{
			if (this.colors == null)
			{
				return;
			}
			if (this.colors.Length == 0)
			{
				return;
			}
			if (this.storeColor == null)
			{
				return;
			}
			int randomWeightedIndex = ActionHelpers.GetRandomWeightedIndex(this.weights);
			if (randomWeightedIndex != -1)
			{
				this.storeColor.Value = this.colors[randomWeightedIndex].Value;
			}
		}

		// Token: 0x04002D08 RID: 11528
		[CompoundArray("Colors", "Color", "Weight")]
		public FsmColor[] colors;

		// Token: 0x04002D09 RID: 11529
		[HasFloatSlider(0f, 1f)]
		public FsmFloat[] weights;

		// Token: 0x04002D0A RID: 11530
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmColor storeColor;
	}
}
