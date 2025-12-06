using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000867 RID: 2151
	[Tooltip("Use a high pass filter to isolate sudden changes in a Vector2 Variable.")]
	[ActionCategory(ActionCategory.Vector2)]
	public class Vector2HighPassFilter : FsmStateAction
	{
		// Token: 0x06003DFC RID: 15868 RVA: 0x00106A08 File Offset: 0x00104C08
		public override void Reset()
		{
			this.vector2Variable = null;
			this.filteringFactor = 0.1f;
		}

		// Token: 0x06003DFD RID: 15869 RVA: 0x00106A24 File Offset: 0x00104C24
		public override void OnEnter()
		{
			this.filteredVector = new Vector2(this.vector2Variable.Value.x, this.vector2Variable.Value.y);
		}

		// Token: 0x06003DFE RID: 15870 RVA: 0x00106A64 File Offset: 0x00104C64
		public override void OnUpdate()
		{
			this.filteredVector.x = this.vector2Variable.Value.x - (this.vector2Variable.Value.x * this.filteringFactor.Value + this.filteredVector.x * (1f - this.filteringFactor.Value));
			this.filteredVector.y = this.vector2Variable.Value.y - (this.vector2Variable.Value.y * this.filteringFactor.Value + this.filteredVector.y * (1f - this.filteringFactor.Value));
			this.vector2Variable.Value = new Vector2(this.filteredVector.x, this.filteredVector.y);
		}

		// Token: 0x04002FAA RID: 12202
		[RequiredField]
		[Tooltip("Vector2 Variable to filter. Should generally come from some constantly updated input.")]
		[UIHint(UIHint.Variable)]
		public FsmVector2 vector2Variable;

		// Token: 0x04002FAB RID: 12203
		[Tooltip("Determines how much influence new changes have.")]
		public FsmFloat filteringFactor;

		// Token: 0x04002FAC RID: 12204
		private Vector2 filteredVector;
	}
}
