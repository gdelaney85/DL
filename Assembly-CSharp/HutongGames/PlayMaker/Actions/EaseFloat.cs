using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020005CC RID: 1484
	[Tooltip("Easing Animation - Float")]
	[ActionCategory(ActionCategory.AnimateVariables)]
	public class EaseFloat : EaseFsmAction
	{
		// Token: 0x060032B5 RID: 12981 RVA: 0x000DDECC File Offset: 0x000DC0CC
		public override void Reset()
		{
			base.Reset();
			this.floatVariable = null;
			this.fromValue = null;
			this.toValue = null;
			this.finishInNextStep = false;
		}

		// Token: 0x060032B6 RID: 12982 RVA: 0x000DDEFC File Offset: 0x000DC0FC
		public override void OnEnter()
		{
			base.OnEnter();
			this.fromFloats = new float[1];
			this.fromFloats[0] = this.fromValue.Value;
			this.toFloats = new float[1];
			this.toFloats[0] = this.toValue.Value;
			this.resultFloats = new float[1];
			this.finishInNextStep = false;
			this.floatVariable.Value = this.fromValue.Value;
		}

		// Token: 0x060032B7 RID: 12983 RVA: 0x000DDF78 File Offset: 0x000DC178
		public override void OnExit()
		{
			base.OnExit();
		}

		// Token: 0x060032B8 RID: 12984 RVA: 0x000DDF80 File Offset: 0x000DC180
		public override void OnUpdate()
		{
			base.OnUpdate();
			if (!this.floatVariable.IsNone && this.isRunning)
			{
				this.floatVariable.Value = this.resultFloats[0];
			}
			if (this.finishInNextStep)
			{
				base.Finish();
				if (this.finishEvent != null)
				{
					base.Fsm.Event(this.finishEvent);
				}
			}
			if (this.finishAction && !this.finishInNextStep)
			{
				if (!this.floatVariable.IsNone)
				{
					this.floatVariable.Value = ((!this.reverse.IsNone) ? ((!this.reverse.Value) ? this.toValue.Value : this.fromValue.Value) : this.toValue.Value);
				}
				this.finishInNextStep = true;
			}
		}

		// Token: 0x0400237E RID: 9086
		[RequiredField]
		public FsmFloat fromValue;

		// Token: 0x0400237F RID: 9087
		[RequiredField]
		public FsmFloat toValue;

		// Token: 0x04002380 RID: 9088
		[UIHint(UIHint.Variable)]
		public FsmFloat floatVariable;

		// Token: 0x04002381 RID: 9089
		private bool finishInNextStep;
	}
}
