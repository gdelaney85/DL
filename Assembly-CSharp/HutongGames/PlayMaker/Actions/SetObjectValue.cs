using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000821 RID: 2081
	[Tooltip("Sets the value of an Object Variable.")]
	[ActionCategory(ActionCategory.UnityObject)]
	public class SetObjectValue : FsmStateAction
	{
		// Token: 0x06003CC8 RID: 15560 RVA: 0x00102310 File Offset: 0x00100510
		public override void Reset()
		{
			this.objectVariable = null;
			this.objectValue = null;
			this.everyFrame = false;
		}

		// Token: 0x06003CC9 RID: 15561 RVA: 0x00102328 File Offset: 0x00100528
		public override void OnEnter()
		{
			this.objectVariable.Value = this.objectValue.Value;
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003CCA RID: 15562 RVA: 0x00102354 File Offset: 0x00100554
		public override void OnUpdate()
		{
			this.objectVariable.Value = this.objectValue.Value;
		}

		// Token: 0x04002E5A RID: 11866
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmObject objectVariable;

		// Token: 0x04002E5B RID: 11867
		[RequiredField]
		public FsmObject objectValue;

		// Token: 0x04002E5C RID: 11868
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;
	}
}
