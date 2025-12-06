using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000811 RID: 2065
	[ActionCategory(ActionCategory.GameObject)]
	[Tooltip("Sets a Game Object's Layer.")]
	public class SetLayer : FsmStateAction
	{
		// Token: 0x06003C84 RID: 15492 RVA: 0x001017BC File Offset: 0x000FF9BC
		public override void Reset()
		{
			this.gameObject = null;
			this.layer = 0;
		}

		// Token: 0x06003C85 RID: 15493 RVA: 0x001017CC File Offset: 0x000FF9CC
		public override void OnEnter()
		{
			this.DoSetLayer();
			base.Finish();
		}

		// Token: 0x06003C86 RID: 15494 RVA: 0x001017DC File Offset: 0x000FF9DC
		private void DoSetLayer()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			ownerDefaultTarget.layer = this.layer;
		}

		// Token: 0x04002E2A RID: 11818
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002E2B RID: 11819
		[UIHint(UIHint.Layer)]
		public int layer;
	}
}
