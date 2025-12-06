using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006D4 RID: 1748
	[ActionCategory(ActionCategory.GameObject)]
	[Tooltip("Gets the Child of a GameObject by Index.\nE.g., O to get the first child. HINT: Use this with an integer variable to iterate through children.")]
	public class GetChildNum : FsmStateAction
	{
		// Token: 0x06003702 RID: 14082 RVA: 0x000EE57C File Offset: 0x000EC77C
		public override void Reset()
		{
			this.gameObject = null;
			this.childIndex = 0;
			this.store = null;
		}

		// Token: 0x06003703 RID: 14083 RVA: 0x000EE598 File Offset: 0x000EC798
		public override void OnEnter()
		{
			this.store.Value = this.DoGetChildNum(base.Fsm.GetOwnerDefaultTarget(this.gameObject));
			base.Finish();
		}

		// Token: 0x06003704 RID: 14084 RVA: 0x000EE5D0 File Offset: 0x000EC7D0
		private GameObject DoGetChildNum(GameObject go)
		{
			return (!(go == null)) ? go.transform.GetChild(this.childIndex.Value % go.transform.childCount).gameObject : null;
		}

		// Token: 0x04002823 RID: 10275
		[Tooltip("The GameObject to search.")]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002824 RID: 10276
		[Tooltip("The index of the child to find.")]
		[RequiredField]
		public FsmInt childIndex;

		// Token: 0x04002825 RID: 10277
		[RequiredField]
		[Tooltip("Store the child in a GameObject variable.")]
		[UIHint(UIHint.Variable)]
		public FsmGameObject store;
	}
}
