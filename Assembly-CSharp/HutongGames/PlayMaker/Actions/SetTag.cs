using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200082E RID: 2094
	[Tooltip("Sets a Game Object's Tag.")]
	[ActionCategory(ActionCategory.GameObject)]
	public class SetTag : FsmStateAction
	{
		// Token: 0x06003D04 RID: 15620 RVA: 0x00102FA8 File Offset: 0x001011A8
		public override void Reset()
		{
			this.gameObject = null;
			this.tag = "Untagged";
		}

		// Token: 0x06003D05 RID: 15621 RVA: 0x00102FC4 File Offset: 0x001011C4
		public override void OnEnter()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget != null)
			{
				ownerDefaultTarget.tag = this.tag.Value;
			}
			base.Finish();
		}

		// Token: 0x04002E93 RID: 11923
		public FsmOwnerDefault gameObject;

		// Token: 0x04002E94 RID: 11924
		[UIHint(UIHint.Tag)]
		public FsmString tag;
	}
}
