using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000787 RID: 1927
	[ActionCategory(ActionCategory.Physics2D)]
	[Tooltip("Sets The degree to which this object is affected by gravity.  NOTE: Game object must have a rigidbody 2D.")]
	public class SetGravity2dScale : ComponentAction<Rigidbody2D>
	{
		// Token: 0x06003A07 RID: 14855 RVA: 0x000F92E4 File Offset: 0x000F74E4
		public override void Reset()
		{
			this.gameObject = null;
			this.gravityScale = 1f;
		}

		// Token: 0x06003A08 RID: 14856 RVA: 0x000F9300 File Offset: 0x000F7500
		public override void OnEnter()
		{
			this.DoSetGravityScale();
			base.Finish();
		}

		// Token: 0x06003A09 RID: 14857 RVA: 0x000F9310 File Offset: 0x000F7510
		private void DoSetGravityScale()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (!base.UpdateCache(ownerDefaultTarget))
			{
				return;
			}
			base.rigidbody2d.gravityScale = this.gravityScale.Value;
		}

		// Token: 0x04002BC7 RID: 11207
		[Tooltip("The GameObject with a Rigidbody 2d attached")]
		[CheckForComponent(typeof(Rigidbody2D))]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002BC8 RID: 11208
		[RequiredField]
		[Tooltip("The gravity scale effect")]
		public FsmFloat gravityScale;
	}
}
