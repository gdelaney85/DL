using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007D0 RID: 2000
	[ActionCategory(ActionCategory.String)]
	[Tooltip("Select a Random String from an array of Strings.")]
	public class SelectRandomString : FsmStateAction
	{
		// Token: 0x06003B6B RID: 15211 RVA: 0x000FE0AC File Offset: 0x000FC2AC
		public override void Reset()
		{
			this.strings = new FsmString[3];
			this.weights = new FsmFloat[]
			{
				1f,
				1f,
				1f
			};
			this.storeString = null;
		}

		// Token: 0x06003B6C RID: 15212 RVA: 0x000FE100 File Offset: 0x000FC300
		public override void OnEnter()
		{
			this.DoSelectRandomString();
			base.Finish();
		}

		// Token: 0x06003B6D RID: 15213 RVA: 0x000FE110 File Offset: 0x000FC310
		private void DoSelectRandomString()
		{
			if (this.strings == null)
			{
				return;
			}
			if (this.strings.Length == 0)
			{
				return;
			}
			if (this.storeString == null)
			{
				return;
			}
			int randomWeightedIndex = ActionHelpers.GetRandomWeightedIndex(this.weights);
			if (randomWeightedIndex != -1)
			{
				this.storeString.Value = this.strings[randomWeightedIndex].Value;
			}
		}

		// Token: 0x04002D0E RID: 11534
		[CompoundArray("Strings", "String", "Weight")]
		public FsmString[] strings;

		// Token: 0x04002D0F RID: 11535
		[HasFloatSlider(0f, 1f)]
		public FsmFloat[] weights;

		// Token: 0x04002D10 RID: 11536
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmString storeString;
	}
}
