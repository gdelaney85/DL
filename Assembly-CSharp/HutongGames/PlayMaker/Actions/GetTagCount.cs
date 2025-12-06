using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000717 RID: 1815
	[Tooltip("Gets the number of Game Objects in the scene with the specified Tag.")]
	[ActionCategory(ActionCategory.GameObject)]
	public class GetTagCount : FsmStateAction
	{
		// Token: 0x0600382A RID: 14378 RVA: 0x000F1BB0 File Offset: 0x000EFDB0
		public override void Reset()
		{
			this.tag = "Untagged";
			this.storeResult = null;
		}

		// Token: 0x0600382B RID: 14379 RVA: 0x000F1BCC File Offset: 0x000EFDCC
		public override void OnEnter()
		{
			GameObject[] array = GameObject.FindGameObjectsWithTag(this.tag.Value);
			if (this.storeResult != null)
			{
				this.storeResult.Value = ((array == null) ? 0 : array.Length);
			}
			base.Finish();
		}

		// Token: 0x04002964 RID: 10596
		[UIHint(UIHint.Tag)]
		public FsmString tag;

		// Token: 0x04002965 RID: 10597
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmInt storeResult;
	}
}
