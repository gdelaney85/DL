using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000861 RID: 2145
	[Tooltip("Select a Random Vector2 from a Vector2 array.")]
	[ActionCategory(ActionCategory.Vector2)]
	public class SelectRandomVector2 : FsmStateAction
	{
		// Token: 0x06003DE0 RID: 15840 RVA: 0x001065A4 File Offset: 0x001047A4
		public override void Reset()
		{
			this.vector2Array = new FsmVector2[3];
			this.weights = new FsmFloat[]
			{
				1f,
				1f,
				1f
			};
			this.storeVector2 = null;
		}

		// Token: 0x06003DE1 RID: 15841 RVA: 0x001065F8 File Offset: 0x001047F8
		public override void OnEnter()
		{
			this.DoSelectRandomColor();
			base.Finish();
		}

		// Token: 0x06003DE2 RID: 15842 RVA: 0x00106608 File Offset: 0x00104808
		private void DoSelectRandomColor()
		{
			if (this.vector2Array == null)
			{
				return;
			}
			if (this.vector2Array.Length == 0)
			{
				return;
			}
			if (this.storeVector2 == null)
			{
				return;
			}
			int randomWeightedIndex = ActionHelpers.GetRandomWeightedIndex(this.weights);
			if (randomWeightedIndex != -1)
			{
				this.storeVector2.Value = this.vector2Array[randomWeightedIndex].Value;
			}
		}

		// Token: 0x04002F93 RID: 12179
		[CompoundArray("Vectors", "Vector", "Weight")]
		[Tooltip("The array of Vectors and respective weights")]
		public FsmVector2[] vector2Array;

		// Token: 0x04002F94 RID: 12180
		[HasFloatSlider(0f, 1f)]
		public FsmFloat[] weights;

		// Token: 0x04002F95 RID: 12181
		[RequiredField]
		[Tooltip("The picked vector2")]
		[UIHint(UIHint.Variable)]
		public FsmVector2 storeVector2;
	}
}
