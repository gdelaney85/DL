using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200062A RID: 1578
	[Tooltip("Copy an Array Variable in another FSM.")]
	[ActionTarget(typeof(PlayMakerFSM), "gameObject,fsmName", false)]
	public class SetFsmArray : BaseFsmVariableAction
	{
		// Token: 0x06003469 RID: 13417 RVA: 0x000E4F7C File Offset: 0x000E317C
		public override void Reset()
		{
			this.gameObject = null;
			this.fsmName = string.Empty;
			this.variableName = null;
			this.setValue = null;
			this.copyValues = true;
		}

		// Token: 0x0600346A RID: 13418 RVA: 0x000E4FB8 File Offset: 0x000E31B8
		public override void OnEnter()
		{
			this.DoSetFsmArrayCopy();
			base.Finish();
		}

		// Token: 0x0600346B RID: 13419 RVA: 0x000E4FC8 File Offset: 0x000E31C8
		private void DoSetFsmArrayCopy()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (!base.UpdateCache(ownerDefaultTarget, this.fsmName.Value))
			{
				return;
			}
			FsmArray fsmArray = this.fsm.FsmVariables.GetFsmArray(this.variableName.Value);
			if (fsmArray != null)
			{
				if (fsmArray.ElementType != this.setValue.ElementType)
				{
					this.LogError(string.Concat(new object[]
					{
						"Can only copy arrays with the same elements type. Found <",
						fsmArray.ElementType,
						"> and <",
						this.setValue.ElementType,
						">"
					}));
					return;
				}
				fsmArray.Resize(0);
				if (this.copyValues)
				{
					fsmArray.Values = (this.setValue.Values.Clone() as object[]);
				}
				else
				{
					fsmArray.Values = this.setValue.Values;
				}
			}
			else
			{
				base.DoVariableNotFound(this.variableName.Value);
			}
		}

		// Token: 0x04002563 RID: 9571
		[RequiredField]
		[Tooltip("The GameObject that owns the FSM.")]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002564 RID: 9572
		[Tooltip("Optional name of FSM on Game Object.")]
		[UIHint(UIHint.FsmName)]
		public FsmString fsmName;

		// Token: 0x04002565 RID: 9573
		[RequiredField]
		[UIHint(UIHint.FsmArray)]
		[Tooltip("The name of the FSM variable.")]
		public FsmString variableName;

		// Token: 0x04002566 RID: 9574
		[UIHint(UIHint.Variable)]
		[RequiredField]
		[Tooltip("Set the content of the array variable.")]
		public FsmArray setValue;

		// Token: 0x04002567 RID: 9575
		[Tooltip("If true, makes copies. if false, values share the same reference and editing one array item value will affect the source and vice versa. Warning, this only affect the current items of the source array. Adding or removing items doesn't affect other FsmArrays.")]
		public bool copyValues;
	}
}
