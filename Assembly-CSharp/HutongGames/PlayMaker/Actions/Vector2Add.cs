using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000864 RID: 2148
	[ActionCategory(ActionCategory.Vector2)]
	[Tooltip("Adds a value to Vector2 Variable.")]
	public class Vector2Add : FsmStateAction
	{
		// Token: 0x06003DED RID: 15853 RVA: 0x001067E0 File Offset: 0x001049E0
		public override void Reset()
		{
			this.vector2Variable = null;
			this.addVector = new FsmVector2
			{
				UseVariable = true
			};
			this.everyFrame = false;
			this.perSecond = false;
		}

		// Token: 0x06003DEE RID: 15854 RVA: 0x00106818 File Offset: 0x00104A18
		public override void OnEnter()
		{
			this.DoVector2Add();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003DEF RID: 15855 RVA: 0x00106834 File Offset: 0x00104A34
		public override void OnUpdate()
		{
			this.DoVector2Add();
		}

		// Token: 0x06003DF0 RID: 15856 RVA: 0x0010683C File Offset: 0x00104A3C
		private void DoVector2Add()
		{
			if (this.perSecond)
			{
				this.vector2Variable.Value = this.vector2Variable.Value + this.addVector.Value * Time.deltaTime;
			}
			else
			{
				this.vector2Variable.Value = this.vector2Variable.Value + this.addVector.Value;
			}
		}

		// Token: 0x04002F9E RID: 12190
		[RequiredField]
		[UIHint(UIHint.Variable)]
		[Tooltip("The vector2 target")]
		public FsmVector2 vector2Variable;

		// Token: 0x04002F9F RID: 12191
		[Tooltip("The vector2 to add")]
		[RequiredField]
		public FsmVector2 addVector;

		// Token: 0x04002FA0 RID: 12192
		[Tooltip("Repeat every frame")]
		public bool everyFrame;

		// Token: 0x04002FA1 RID: 12193
		[Tooltip("Add the value on a per second bases.")]
		public bool perSecond;
	}
}
