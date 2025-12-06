using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200078E RID: 1934
	[Tooltip("Forces a Game Object's Rigid Body 2D to Sleep at least one frame.")]
	[ActionCategory(ActionCategory.Physics2D)]
	public class Sleep2d : ComponentAction<Rigidbody2D>
	{
		// Token: 0x06003A27 RID: 14887 RVA: 0x000F9AE4 File Offset: 0x000F7CE4
		public override void Reset()
		{
			this.gameObject = null;
		}

		// Token: 0x06003A28 RID: 14888 RVA: 0x000F9AF0 File Offset: 0x000F7CF0
		public override void OnEnter()
		{
			this.DoSleep();
			base.Finish();
		}

		// Token: 0x06003A29 RID: 14889 RVA: 0x000F9B00 File Offset: 0x000F7D00
		private void DoSleep()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (!base.UpdateCache(ownerDefaultTarget))
			{
				return;
			}
			base.rigidbody2d.Sleep();
		}

		// Token: 0x04002BEA RID: 11242
		[CheckForComponent(typeof(Rigidbody2D))]
		[Tooltip("The GameObject with a Rigidbody2d attached")]
		[RequiredField]
		public FsmOwnerDefault gameObject;
	}
}
