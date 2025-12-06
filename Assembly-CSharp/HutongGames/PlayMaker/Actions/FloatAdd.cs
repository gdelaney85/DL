using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000688 RID: 1672
	[Tooltip("Adds a value to a Float Variable.")]
	[ActionCategory(ActionCategory.Math)]
	public class FloatAdd : FsmStateAction
	{
		// Token: 0x060035EE RID: 13806 RVA: 0x000EA7A0 File Offset: 0x000E89A0
		public override void Reset()
		{
			this.floatVariable = null;
			this.add = null;
			this.everyFrame = false;
			this.perSecond = false;
		}

		// Token: 0x060035EF RID: 13807 RVA: 0x000EA7C0 File Offset: 0x000E89C0
		public override void OnEnter()
		{
			this.DoFloatAdd();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060035F0 RID: 13808 RVA: 0x000EA7DC File Offset: 0x000E89DC
		public override void OnUpdate()
		{
			this.DoFloatAdd();
		}

		// Token: 0x060035F1 RID: 13809 RVA: 0x000EA7E4 File Offset: 0x000E89E4
		private void DoFloatAdd()
		{
			if (!this.perSecond)
			{
				this.floatVariable.Value += this.add.Value;
			}
			else
			{
				this.floatVariable.Value += this.add.Value * Time.deltaTime;
			}
		}

		// Token: 0x040026E7 RID: 9959
		[RequiredField]
		[Tooltip("The Float variable to add to.")]
		[UIHint(UIHint.Variable)]
		public FsmFloat floatVariable;

		// Token: 0x040026E8 RID: 9960
		[Tooltip("Amount to add.")]
		[RequiredField]
		public FsmFloat add;

		// Token: 0x040026E9 RID: 9961
		[Tooltip("Repeat every frame while the state is active.")]
		public bool everyFrame;

		// Token: 0x040026EA RID: 9962
		[Tooltip("Used with Every Frame. Adds the value over one second to make the operation frame rate independent.")]
		public bool perSecond;
	}
}
