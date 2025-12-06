using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200086B RID: 2155
	[Tooltip("Use a low pass filter to reduce the influence of sudden changes in a Vector2 Variable.")]
	[ActionCategory(ActionCategory.Vector2)]
	public class Vector2LowPassFilter : FsmStateAction
	{
		// Token: 0x06003E0D RID: 15885 RVA: 0x00106E1C File Offset: 0x0010501C
		public override void Reset()
		{
			this.vector2Variable = null;
			this.filteringFactor = 0.1f;
		}

		// Token: 0x06003E0E RID: 15886 RVA: 0x00106E38 File Offset: 0x00105038
		public override void OnEnter()
		{
			this.filteredVector = new Vector2(this.vector2Variable.Value.x, this.vector2Variable.Value.y);
		}

		// Token: 0x06003E0F RID: 15887 RVA: 0x00106E78 File Offset: 0x00105078
		public override void OnUpdate()
		{
			this.filteredVector.x = this.vector2Variable.Value.x * this.filteringFactor.Value + this.filteredVector.x * (1f - this.filteringFactor.Value);
			this.filteredVector.y = this.vector2Variable.Value.y * this.filteringFactor.Value + this.filteredVector.y * (1f - this.filteringFactor.Value);
			this.vector2Variable.Value = new Vector2(this.filteredVector.x, this.filteredVector.y);
		}

		// Token: 0x04002FBD RID: 12221
		[Tooltip("Vector2 Variable to filter. Should generally come from some constantly updated input")]
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmVector2 vector2Variable;

		// Token: 0x04002FBE RID: 12222
		[Tooltip("Determines how much influence new changes have. E.g., 0.1 keeps 10 percent of the unfiltered vector and 90 percent of the previously filtered value")]
		public FsmFloat filteringFactor;

		// Token: 0x04002FBF RID: 12223
		private Vector2 filteredVector;
	}
}
