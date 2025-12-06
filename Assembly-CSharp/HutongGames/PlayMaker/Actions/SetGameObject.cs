using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000809 RID: 2057
	[Tooltip("Sets the value of a Game Object Variable.")]
	[ActionCategory(ActionCategory.GameObject)]
	public class SetGameObject : FsmStateAction
	{
		// Token: 0x06003C63 RID: 15459 RVA: 0x001013B8 File Offset: 0x000FF5B8
		public override void Reset()
		{
			this.variable = null;
			this.gameObject = null;
			this.everyFrame = false;
		}

		// Token: 0x06003C64 RID: 15460 RVA: 0x001013D0 File Offset: 0x000FF5D0
		public override void OnEnter()
		{
			this.variable.Value = this.gameObject.Value;
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003C65 RID: 15461 RVA: 0x001013FC File Offset: 0x000FF5FC
		public override void OnUpdate()
		{
			this.variable.Value = this.gameObject.Value;
		}

		// Token: 0x04002E14 RID: 11796
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmGameObject variable;

		// Token: 0x04002E15 RID: 11797
		public FsmGameObject gameObject;

		// Token: 0x04002E16 RID: 11798
		public bool everyFrame;
	}
}
