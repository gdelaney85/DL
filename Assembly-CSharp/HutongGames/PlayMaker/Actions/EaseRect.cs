using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020005CF RID: 1487
	[ActionCategory("AnimateVariables")]
	[Tooltip("Easing Animation - Rect.")]
	public class EaseRect : EaseFsmAction
	{
		// Token: 0x060032DF RID: 13023 RVA: 0x000DF090 File Offset: 0x000DD290
		public override void Reset()
		{
			base.Reset();
			this.rectVariable = null;
			this.fromValue = null;
			this.toValue = null;
			this.finishInNextStep = false;
		}

		// Token: 0x060032E0 RID: 13024 RVA: 0x000DF0C0 File Offset: 0x000DD2C0
		public override void OnEnter()
		{
			base.OnEnter();
			this.fromFloats = new float[4];
			this.fromFloats[0] = this.fromValue.Value.x;
			this.fromFloats[1] = this.fromValue.Value.y;
			this.fromFloats[2] = this.fromValue.Value.width;
			this.fromFloats[3] = this.fromValue.Value.height;
			this.toFloats = new float[4];
			this.toFloats[0] = this.toValue.Value.x;
			this.toFloats[1] = this.toValue.Value.y;
			this.toFloats[2] = this.toValue.Value.width;
			this.toFloats[3] = this.toValue.Value.height;
			this.resultFloats = new float[4];
			this.finishInNextStep = false;
			this.rectVariable.Value = this.fromValue.Value;
		}

		// Token: 0x060032E1 RID: 13025 RVA: 0x000DF1F0 File Offset: 0x000DD3F0
		public override void OnExit()
		{
			base.OnExit();
		}

		// Token: 0x060032E2 RID: 13026 RVA: 0x000DF1F8 File Offset: 0x000DD3F8
		public override void OnUpdate()
		{
			base.OnUpdate();
			if (!this.rectVariable.IsNone && this.isRunning)
			{
				this.rectVariable.Value = new Rect(this.resultFloats[0], this.resultFloats[1], this.resultFloats[2], this.resultFloats[3]);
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
				if (!this.rectVariable.IsNone)
				{
					this.rectVariable.Value = new Rect((!this.reverse.IsNone) ? ((!this.reverse.Value) ? this.toValue.Value.x : this.fromValue.Value.x) : this.toValue.Value.x, (!this.reverse.IsNone) ? ((!this.reverse.Value) ? this.toValue.Value.y : this.fromValue.Value.y) : this.toValue.Value.y, (!this.reverse.IsNone) ? ((!this.reverse.Value) ? this.toValue.Value.width : this.fromValue.Value.width) : this.toValue.Value.width, (!this.reverse.IsNone) ? ((!this.reverse.Value) ? this.toValue.Value.height : this.fromValue.Value.height) : this.toValue.Value.height);
				}
				this.finishInNextStep = true;
			}
		}

		// Token: 0x040023B5 RID: 9141
		[RequiredField]
		public FsmRect fromValue;

		// Token: 0x040023B6 RID: 9142
		[RequiredField]
		public FsmRect toValue;

		// Token: 0x040023B7 RID: 9143
		[UIHint(UIHint.Variable)]
		public FsmRect rectVariable;

		// Token: 0x040023B8 RID: 9144
		private bool finishInNextStep;
	}
}
