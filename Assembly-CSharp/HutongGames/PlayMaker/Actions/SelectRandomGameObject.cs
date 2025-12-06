using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007CF RID: 1999
	[Tooltip("Selects a Random Game Object from an array of Game Objects.")]
	[ActionCategory(ActionCategory.GameObject)]
	public class SelectRandomGameObject : FsmStateAction
	{
		// Token: 0x06003B67 RID: 15207 RVA: 0x000FDFE0 File Offset: 0x000FC1E0
		public override void Reset()
		{
			this.gameObjects = new FsmGameObject[3];
			this.weights = new FsmFloat[]
			{
				1f,
				1f,
				1f
			};
			this.storeGameObject = null;
		}

		// Token: 0x06003B68 RID: 15208 RVA: 0x000FE034 File Offset: 0x000FC234
		public override void OnEnter()
		{
			this.DoSelectRandomGameObject();
			base.Finish();
		}

		// Token: 0x06003B69 RID: 15209 RVA: 0x000FE044 File Offset: 0x000FC244
		private void DoSelectRandomGameObject()
		{
			if (this.gameObjects == null)
			{
				return;
			}
			if (this.gameObjects.Length == 0)
			{
				return;
			}
			if (this.storeGameObject == null)
			{
				return;
			}
			int randomWeightedIndex = ActionHelpers.GetRandomWeightedIndex(this.weights);
			if (randomWeightedIndex != -1)
			{
				this.storeGameObject.Value = this.gameObjects[randomWeightedIndex].Value;
			}
		}

		// Token: 0x04002D0B RID: 11531
		[CompoundArray("Game Objects", "Game Object", "Weight")]
		public FsmGameObject[] gameObjects;

		// Token: 0x04002D0C RID: 11532
		[HasFloatSlider(0f, 1f)]
		public FsmFloat[] weights;

		// Token: 0x04002D0D RID: 11533
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmGameObject storeGameObject;
	}
}
