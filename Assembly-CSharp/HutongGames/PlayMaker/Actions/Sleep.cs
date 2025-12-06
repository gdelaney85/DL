using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000836 RID: 2102
	[ActionCategory(ActionCategory.Physics)]
	[Tooltip("Forces a Game Object's Rigid Body to Sleep at least one frame.")]
	public class Sleep : ComponentAction<Rigidbody>
	{
		// Token: 0x06003D2B RID: 15659 RVA: 0x00103954 File Offset: 0x00101B54
		public override void Reset()
		{
			this.gameObject = null;
		}

		// Token: 0x06003D2C RID: 15660 RVA: 0x00103960 File Offset: 0x00101B60
		public override void OnEnter()
		{
			this.DoSleep();
			base.Finish();
		}

		// Token: 0x06003D2D RID: 15661 RVA: 0x00103970 File Offset: 0x00101B70
		private void DoSleep()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (base.UpdateCache(ownerDefaultTarget))
			{
				base.rigidbody.Sleep();
			}
		}

		// Token: 0x04002EBA RID: 11962
		[RequiredField]
		[CheckForComponent(typeof(Rigidbody))]
		public FsmOwnerDefault gameObject;
	}
}
