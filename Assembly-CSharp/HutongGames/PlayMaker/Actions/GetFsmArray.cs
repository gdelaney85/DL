using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000628 RID: 1576
	[ActionTarget(typeof(PlayMakerFSM), "gameObject,fsmName", false)]
	[Tooltip("Copy an Array Variable from another FSM.")]
	public class GetFsmArray : BaseFsmVariableAction
	{
		// Token: 0x06003460 RID: 13408 RVA: 0x000E4CBC File Offset: 0x000E2EBC
		public override void Reset()
		{
			this.gameObject = null;
			this.fsmName = string.Empty;
			this.variableName = null;
			this.storeValue = null;
			this.copyValues = true;
		}

		// Token: 0x06003461 RID: 13409 RVA: 0x000E4CF8 File Offset: 0x000E2EF8
		public override void OnEnter()
		{
			this.DoSetFsmArrayCopy();
			base.Finish();
		}

		// Token: 0x06003462 RID: 13410 RVA: 0x000E4D08 File Offset: 0x000E2F08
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
				if (fsmArray.ElementType != this.storeValue.ElementType)
				{
					this.LogError(string.Concat(new object[]
					{
						"Can only copy arrays with the same elements type. Found <",
						fsmArray.ElementType,
						"> and <",
						this.storeValue.ElementType,
						">"
					}));
					return;
				}
				this.storeValue.Resize(0);
				if (this.copyValues)
				{
					this.storeValue.Values = (fsmArray.Values.Clone() as object[]);
				}
				else
				{
					this.storeValue.Values = fsmArray.Values;
				}
			}
			else
			{
				base.DoVariableNotFound(this.variableName.Value);
			}
		}

		// Token: 0x04002558 RID: 9560
		[Tooltip("The GameObject that owns the FSM.")]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002559 RID: 9561
		[UIHint(UIHint.FsmName)]
		[Tooltip("Optional name of FSM on Game Object.")]
		public FsmString fsmName;

		// Token: 0x0400255A RID: 9562
		[UIHint(UIHint.FsmArray)]
		[RequiredField]
		[Tooltip("The name of the FSM variable.")]
		public FsmString variableName;

		// Token: 0x0400255B RID: 9563
		[UIHint(UIHint.Variable)]
		[Tooltip("Get the content of the array variable.")]
		[RequiredField]
		public FsmArray storeValue;

		// Token: 0x0400255C RID: 9564
		[Tooltip("If true, makes copies. if false, values share the same reference and editing one array item value will affect the source and vice versa. Warning, this only affect the current items of the source array. Adding or removing items doesn't affect other FsmArrays.")]
		public bool copyValues;
	}
}
