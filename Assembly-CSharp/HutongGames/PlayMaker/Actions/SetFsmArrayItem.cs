using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200062B RID: 1579
	[Tooltip("Set an item in an Array Variable in another FSM.")]
	[ActionTarget(typeof(PlayMakerFSM), "gameObject,fsmName", false)]
	public class SetFsmArrayItem : BaseFsmVariableIndexAction
	{
		// Token: 0x0600346D RID: 13421 RVA: 0x000E50E4 File Offset: 0x000E32E4
		public override void Reset()
		{
			this.gameObject = null;
			this.fsmName = string.Empty;
			this.value = null;
		}

		// Token: 0x0600346E RID: 13422 RVA: 0x000E5104 File Offset: 0x000E3304
		public override void OnEnter()
		{
			this.DoSetFsmArray();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600346F RID: 13423 RVA: 0x000E5120 File Offset: 0x000E3320
		private void DoSetFsmArray()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (!base.UpdateCache(ownerDefaultTarget, this.fsmName.Value))
			{
				return;
			}
			FsmArray fsmArray = this.fsm.FsmVariables.GetFsmArray(this.variableName.Value);
			if (fsmArray != null)
			{
				if (this.index.Value < 0 || this.index.Value >= fsmArray.Length)
				{
					base.Fsm.Event(this.indexOutOfRange);
					base.Finish();
					return;
				}
				if (fsmArray.ElementType == this.value.NamedVar.VariableType)
				{
					fsmArray.Set(this.index.Value, this.value.GetValue());
				}
				else
				{
					this.LogWarning("Incompatible variable type: " + this.variableName.Value);
				}
			}
			else
			{
				base.DoVariableNotFound(this.variableName.Value);
			}
		}

		// Token: 0x06003470 RID: 13424 RVA: 0x000E5228 File Offset: 0x000E3428
		public override void OnUpdate()
		{
			this.DoSetFsmArray();
		}

		// Token: 0x04002568 RID: 9576
		[RequiredField]
		[Tooltip("The GameObject that owns the FSM.")]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002569 RID: 9577
		[Tooltip("Optional name of FSM on Game Object.")]
		[UIHint(UIHint.FsmName)]
		public FsmString fsmName;

		// Token: 0x0400256A RID: 9578
		[UIHint(UIHint.FsmArray)]
		[Tooltip("The name of the FSM variable.")]
		[RequiredField]
		public FsmString variableName;

		// Token: 0x0400256B RID: 9579
		[Tooltip("The index into the array.")]
		public FsmInt index;

		// Token: 0x0400256C RID: 9580
		[RequiredField]
		[Tooltip("Set the value of the array at the specified index.")]
		public FsmVar value;

		// Token: 0x0400256D RID: 9581
		[Tooltip("Repeat every frame. Useful if the value is changing.")]
		public bool everyFrame;
	}
}
