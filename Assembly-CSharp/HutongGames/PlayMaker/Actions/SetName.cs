using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000820 RID: 2080
	[ActionCategory(ActionCategory.GameObject)]
	[Tooltip("Sets a Game Object's Name.")]
	public class SetName : FsmStateAction
	{
		// Token: 0x06003CC4 RID: 15556 RVA: 0x001022A8 File Offset: 0x001004A8
		public override void Reset()
		{
			this.gameObject = null;
			this.name = null;
		}

		// Token: 0x06003CC5 RID: 15557 RVA: 0x001022B8 File Offset: 0x001004B8
		public override void OnEnter()
		{
			this.DoSetLayer();
			base.Finish();
		}

		// Token: 0x06003CC6 RID: 15558 RVA: 0x001022C8 File Offset: 0x001004C8
		private void DoSetLayer()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			ownerDefaultTarget.name = this.name.Value;
		}

		// Token: 0x04002E58 RID: 11864
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002E59 RID: 11865
		[RequiredField]
		public FsmString name;
	}
}
