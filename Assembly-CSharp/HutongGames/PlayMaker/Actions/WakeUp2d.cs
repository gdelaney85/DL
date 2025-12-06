using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000793 RID: 1939
	[ActionCategory(ActionCategory.Physics2D)]
	[Tooltip("Forces a Game Object's Rigid Body 2D to wake up.")]
	public class WakeUp2d : ComponentAction<Rigidbody2D>
	{
		// Token: 0x06003A40 RID: 14912 RVA: 0x000FA2C4 File Offset: 0x000F84C4
		public override void Reset()
		{
			this.gameObject = null;
		}

		// Token: 0x06003A41 RID: 14913 RVA: 0x000FA2D0 File Offset: 0x000F84D0
		public override void OnEnter()
		{
			this.DoWakeUp();
			base.Finish();
		}

		// Token: 0x06003A42 RID: 14914 RVA: 0x000FA2E0 File Offset: 0x000F84E0
		private void DoWakeUp()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (!base.UpdateCache(ownerDefaultTarget))
			{
				return;
			}
			base.rigidbody2d.WakeUp();
		}

		// Token: 0x04002C05 RID: 11269
		[RequiredField]
		[CheckForComponent(typeof(Rigidbody2D))]
		[Tooltip("The GameObject with a Rigidbody2d attached")]
		public FsmOwnerDefault gameObject;
	}
}
