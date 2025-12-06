using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007D1 RID: 2001
	[Tooltip("Select a Random Vector3 from a Vector3 array.")]
	[ActionCategory(ActionCategory.Vector3)]
	public class SelectRandomVector3 : FsmStateAction
	{
		// Token: 0x06003B6F RID: 15215 RVA: 0x000FE178 File Offset: 0x000FC378
		public override void Reset()
		{
			this.vector3Array = new FsmVector3[3];
			this.weights = new FsmFloat[]
			{
				1f,
				1f,
				1f
			};
			this.storeVector3 = null;
		}

		// Token: 0x06003B70 RID: 15216 RVA: 0x000FE1CC File Offset: 0x000FC3CC
		public override void OnEnter()
		{
			this.DoSelectRandomColor();
			base.Finish();
		}

		// Token: 0x06003B71 RID: 15217 RVA: 0x000FE1DC File Offset: 0x000FC3DC
		private void DoSelectRandomColor()
		{
			if (this.vector3Array == null)
			{
				return;
			}
			if (this.vector3Array.Length == 0)
			{
				return;
			}
			if (this.storeVector3 == null)
			{
				return;
			}
			int randomWeightedIndex = ActionHelpers.GetRandomWeightedIndex(this.weights);
			if (randomWeightedIndex != -1)
			{
				this.storeVector3.Value = this.vector3Array[randomWeightedIndex].Value;
			}
		}

		// Token: 0x04002D11 RID: 11537
		[CompoundArray("Vectors", "Vector", "Weight")]
		public FsmVector3[] vector3Array;

		// Token: 0x04002D12 RID: 11538
		[HasFloatSlider(0f, 1f)]
		public FsmFloat[] weights;

		// Token: 0x04002D13 RID: 11539
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmVector3 storeVector3;
	}
}
