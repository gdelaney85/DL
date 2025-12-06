using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200070B RID: 1803
	[ActionCategory(ActionCategory.GameObject)]
	[Tooltip("Gets the top most parent of the Game Object.\nIf the game object has no parent, returns itself.")]
	public class GetRoot : FsmStateAction
	{
		// Token: 0x060037F4 RID: 14324 RVA: 0x000F13F8 File Offset: 0x000EF5F8
		public override void Reset()
		{
			this.gameObject = null;
			this.storeRoot = null;
		}

		// Token: 0x060037F5 RID: 14325 RVA: 0x000F1408 File Offset: 0x000EF608
		public override void OnEnter()
		{
			this.DoGetRoot();
			base.Finish();
		}

		// Token: 0x060037F6 RID: 14326 RVA: 0x000F1418 File Offset: 0x000EF618
		private void DoGetRoot()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			this.storeRoot.Value = ownerDefaultTarget.transform.root.gameObject;
		}

		// Token: 0x04002938 RID: 10552
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002939 RID: 10553
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmGameObject storeRoot;
	}
}
