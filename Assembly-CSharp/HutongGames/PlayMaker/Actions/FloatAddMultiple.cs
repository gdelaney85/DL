using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000689 RID: 1673
	[Tooltip("Adds multipe float variables to float variable.")]
	[ActionCategory(ActionCategory.Math)]
	public class FloatAddMultiple : FsmStateAction
	{
		// Token: 0x060035F3 RID: 13811 RVA: 0x000EA84C File Offset: 0x000E8A4C
		public override void Reset()
		{
			this.floatVariables = null;
			this.addTo = null;
			this.everyFrame = false;
		}

		// Token: 0x060035F4 RID: 13812 RVA: 0x000EA864 File Offset: 0x000E8A64
		public override void OnEnter()
		{
			this.DoFloatAdd();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060035F5 RID: 13813 RVA: 0x000EA880 File Offset: 0x000E8A80
		public override void OnUpdate()
		{
			this.DoFloatAdd();
		}

		// Token: 0x060035F6 RID: 13814 RVA: 0x000EA888 File Offset: 0x000E8A88
		private void DoFloatAdd()
		{
			for (int i = 0; i < this.floatVariables.Length; i++)
			{
				this.addTo.Value += this.floatVariables[i].Value;
			}
		}

		// Token: 0x040026EB RID: 9963
		[UIHint(UIHint.Variable)]
		[Tooltip("The float variables to add.")]
		public FsmFloat[] floatVariables;

		// Token: 0x040026EC RID: 9964
		[UIHint(UIHint.Variable)]
		[Tooltip("Add to this variable.")]
		[RequiredField]
		public FsmFloat addTo;

		// Token: 0x040026ED RID: 9965
		[Tooltip("Repeat every frame while the state is active.")]
		public bool everyFrame;
	}
}
