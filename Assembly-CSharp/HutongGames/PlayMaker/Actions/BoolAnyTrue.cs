using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000638 RID: 1592
	[Tooltip("Tests if any of the given Bool Variables are True.")]
	[ActionCategory(ActionCategory.Logic)]
	public class BoolAnyTrue : FsmStateAction
	{
		// Token: 0x0600349D RID: 13469 RVA: 0x000E5D30 File Offset: 0x000E3F30
		public override void Reset()
		{
			this.boolVariables = null;
			this.sendEvent = null;
			this.storeResult = null;
			this.everyFrame = false;
		}

		// Token: 0x0600349E RID: 13470 RVA: 0x000E5D50 File Offset: 0x000E3F50
		public override void OnEnter()
		{
			this.DoAnyTrue();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600349F RID: 13471 RVA: 0x000E5D6C File Offset: 0x000E3F6C
		public override void OnUpdate()
		{
			this.DoAnyTrue();
		}

		// Token: 0x060034A0 RID: 13472 RVA: 0x000E5D74 File Offset: 0x000E3F74
		private void DoAnyTrue()
		{
			if (this.boolVariables.Length == 0)
			{
				return;
			}
			this.storeResult.Value = false;
			for (int i = 0; i < this.boolVariables.Length; i++)
			{
				if (this.boolVariables[i].Value)
				{
					base.Fsm.Event(this.sendEvent);
					this.storeResult.Value = true;
					return;
				}
			}
		}

		// Token: 0x0400259E RID: 9630
		[Tooltip("The Bool variables to check.")]
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmBool[] boolVariables;

		// Token: 0x0400259F RID: 9631
		[Tooltip("Event to send if any of the Bool variables are True.")]
		public FsmEvent sendEvent;

		// Token: 0x040025A0 RID: 9632
		[Tooltip("Store the result in a Bool variable.")]
		[UIHint(UIHint.Variable)]
		public FsmBool storeResult;

		// Token: 0x040025A1 RID: 9633
		[Tooltip("Repeat every frame while the state is active.")]
		public bool everyFrame;
	}
}
