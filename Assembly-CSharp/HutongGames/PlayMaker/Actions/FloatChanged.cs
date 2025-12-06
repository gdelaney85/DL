using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200068A RID: 1674
	[ActionCategory(ActionCategory.Logic)]
	[Tooltip("Tests if the value of a Float variable changed. Use this to send an event on change, or store a bool that can be used in other operations.")]
	public class FloatChanged : FsmStateAction
	{
		// Token: 0x060035F8 RID: 13816 RVA: 0x000EA8D8 File Offset: 0x000E8AD8
		public override void Reset()
		{
			this.floatVariable = null;
			this.changedEvent = null;
			this.storeResult = null;
		}

		// Token: 0x060035F9 RID: 13817 RVA: 0x000EA8F0 File Offset: 0x000E8AF0
		public override void OnEnter()
		{
			if (this.floatVariable.IsNone)
			{
				base.Finish();
				return;
			}
			this.previousValue = this.floatVariable.Value;
		}

		// Token: 0x060035FA RID: 13818 RVA: 0x000EA928 File Offset: 0x000E8B28
		public override void OnUpdate()
		{
			this.storeResult.Value = false;
			if (this.floatVariable.Value != this.previousValue)
			{
				this.previousValue = this.floatVariable.Value;
				this.storeResult.Value = true;
				base.Fsm.Event(this.changedEvent);
			}
		}

		// Token: 0x040026EE RID: 9966
		[RequiredField]
		[UIHint(UIHint.Variable)]
		[Tooltip("The Float variable to watch for a change.")]
		public FsmFloat floatVariable;

		// Token: 0x040026EF RID: 9967
		[Tooltip("Event to send if the float variable changes.")]
		public FsmEvent changedEvent;

		// Token: 0x040026F0 RID: 9968
		[Tooltip("Set to True if the float variable changes.")]
		[UIHint(UIHint.Variable)]
		public FsmBool storeResult;

		// Token: 0x040026F1 RID: 9969
		private float previousValue;
	}
}
