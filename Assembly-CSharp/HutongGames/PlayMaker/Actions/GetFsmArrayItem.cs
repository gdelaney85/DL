using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000629 RID: 1577
	[ActionTarget(typeof(PlayMakerFSM), "gameObject,fsmName", false)]
	[Tooltip("Gets an item in an Array Variable in another FSM.")]
	public class GetFsmArrayItem : BaseFsmVariableIndexAction
	{
		// Token: 0x06003464 RID: 13412 RVA: 0x000E4E28 File Offset: 0x000E3028
		public override void Reset()
		{
			this.gameObject = null;
			this.fsmName = string.Empty;
			this.storeValue = null;
		}

		// Token: 0x06003465 RID: 13413 RVA: 0x000E4E48 File Offset: 0x000E3048
		public override void OnEnter()
		{
			this.DoGetFsmArray();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003466 RID: 13414 RVA: 0x000E4E64 File Offset: 0x000E3064
		private void DoGetFsmArray()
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
				if (fsmArray.ElementType == this.storeValue.NamedVar.VariableType)
				{
					this.storeValue.SetValue(fsmArray.Get(this.index.Value));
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

		// Token: 0x06003467 RID: 13415 RVA: 0x000E4F6C File Offset: 0x000E316C
		public override void OnUpdate()
		{
			this.DoGetFsmArray();
		}

		// Token: 0x0400255D RID: 9565
		[Tooltip("The GameObject that owns the FSM.")]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x0400255E RID: 9566
		[Tooltip("Optional name of FSM on Game Object.")]
		[UIHint(UIHint.FsmName)]
		public FsmString fsmName;

		// Token: 0x0400255F RID: 9567
		[Tooltip("The name of the FSM variable.")]
		[RequiredField]
		[UIHint(UIHint.FsmArray)]
		public FsmString variableName;

		// Token: 0x04002560 RID: 9568
		[Tooltip("The index into the array.")]
		public FsmInt index;

		// Token: 0x04002561 RID: 9569
		[UIHint(UIHint.Variable)]
		[RequiredField]
		[Tooltip("Get the value of the array at the specified index.")]
		public FsmVar storeValue;

		// Token: 0x04002562 RID: 9570
		[Tooltip("Repeat every frame. Useful if the value is changing.")]
		public bool everyFrame;
	}
}
